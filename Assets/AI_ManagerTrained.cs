using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AI_ManagerTrained : MonoBehaviour
{
    public static AI_ManagerTrained Instance;
    public TMP_Text aiExplanationText;

    private List<string> explanationLog = new List<string>();
    private DecisionNode decisionTree;

    private void Awake()
    {
        Instance = this;

        // Load student-trained logic
        var choices = PlayerTrainingData.Instance?.choices ?? TrainingSaver.Load();
        
        if (choices == null || choices.Count == 0)
        {
            Debug.LogWarning("No training data found! AI will use default decision tree.");
            choices = new System.Collections.Generic.List<QuestionOption>();
            // Add a default simple choice so the tree isn't empty
            choices.Add(new QuestionOption(QuestionID.ColorVsNumber, true));
        }
        
        decisionTree = DecisionTreeBuilder.BuildTree(choices);

        // Validate the tree
        if (decisionTree == null)
        {
            Debug.LogError("Failed to build decision tree! Creating fallback.");
            decisionTree = CreateFallbackTree();
        }

        // Draw the tree on UI at start
        if (DecisionTreeVisualizer.Instance != null)
            DecisionTreeVisualizer.Instance.DrawTree(decisionTree);
    }

    private DecisionNode CreateFallbackTree()
    {
        // Simple fallback: if card matches, play it; otherwise draw
        return new DecisionNode
        {
            label = "Does card match?",
            condition = (game) => game.currentCard.Matches(game.topCard),
            yes = new DecisionNode { result = "Play Matching Card" },
            no = new DecisionNode { result = "Draw Card" }
        };
    }

    public Card ChooseCard(Player ai, Card topCard)
    {
        Debug.Log($"AI ChooseCard: TopCard = {topCard} (Color: {topCard.Color}, Type: {topCard.Type})");
        
        GameState game = new GameState();
        game.topCard = topCard;

        explanationLog.Clear();

        foreach (Card card in ai.Hand)
        {
            game.currentCard = card;

            List<DecisionNode> path = new List<DecisionNode>();
            string result = TraverseTree(decisionTree, game, path);

            // Highlight AI path visually
            if (DecisionTreeVisualizer.Instance != null)
                StartCoroutine(DecisionTreeVisualizer.Instance.HighlightPathCoroutine(path, 0.5f));

            bool matches = card.Matches(topCard);
            Debug.Log($"AI considering {card}: Decision='{result}', Matches={matches}");

            // ALWAYS play a matching card (override decision tree if it says to draw/save but we have a match)
            if (matches)
            {
                // Set wild color intelligently
                if (card.Type == CardType.Wild || card.Type == CardType.WildDrawFour)
                {
                    card.Color = ChooseBestColorForAI(ai);
                    Debug.Log($"AI set wild card color to: {card.Color}");
                }

                // Update reasoning text
                if (aiExplanationText != null)
                    aiExplanationText.text = $"AI chose {card}\n" + string.Join("\n", explanationLog);

                Debug.Log($"AI decided to play {card}");
                return card;
            }
        }

        if (aiExplanationText != null)
            aiExplanationText.text = "AI found no matching card and will draw.";

        return null;
    }

    private string TraverseTree(DecisionNode node, GameState game, List<DecisionNode> path)
    {
        if (node == null)
        {
            Debug.LogError("Null node in decision tree! Returning default action.");
            return "Draw Card";
        }

        if (node.result != null)
            return node.result;

        path.Add(node);
        bool decision = node.condition(game);
        explanationLog.Add($"Checked: {node.label} → {(decision ? "Yes" : "No")}");

        DecisionNode nextNode = decision ? node.yes : node.no;
        
        if (nextNode == null)
        {
            Debug.LogError($"Missing child node in tree at '{node.label}'! Decision was {decision}");
            return "Draw Card";
        }

        return TraverseTree(nextNode, game, path);
    }

    /// <summary>
    /// Choose the best color for AI when playing a wild card
    /// Strategy: Pick the color that AI has the most cards of
    /// </summary>
    private CardColor ChooseBestColorForAI(Player ai)
    {
        int[] colorCounts = new int[4]; // Red, Blue, Green, Yellow

        // Count how many of each color the AI has
        foreach (Card card in ai.Hand)
        {
            if (card.Color != CardColor.None)
            {
                colorCounts[(int)card.Color]++;
            }
        }

        // Find the color with the most cards
        int maxCount = 0;
        CardColor bestColor = CardColor.Red; // Default

        for (int i = 0; i < 4; i++)
        {
            if (colorCounts[i] > maxCount)
            {
                maxCount = colorCounts[i];
                bestColor = (CardColor)i;
            }
        }

        Debug.Log($"AI color counts - Red:{colorCounts[0]}, Blue:{colorCounts[1]}, Green:{colorCounts[2]}, Yellow:{colorCounts[3]} - Chose:{bestColor}");
        return bestColor;
    }
}
