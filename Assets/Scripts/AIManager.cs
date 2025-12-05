using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AIManager : MonoBehaviour {
    public static AIManager Instance;

    void Awake() {
        Instance = this;
    }

    public Card ChooseCard(Player ai, Card topCard) {
        // 1️⃣ Build a simple decision tree for the current decision process
        List<QuestionOption> options = new List<QuestionOption> {
            new QuestionOption(QuestionID.ColorVsNumber, true),
            new QuestionOption(QuestionID.WildNowOrLater, true),
            new QuestionOption(QuestionID.SpecialVsNormal, true)
        };

        DecisionNode root = DecisionTreeBuilder.BuildTree(options);

        // Draw visual tree
        DecisionTreeVisualizer.Instance.DrawTree(root);

        Card chosenCard = null;
        List<DecisionNode> visitedNodes = new();

        // 2️⃣ Evaluate all playable cards using the decision tree
        foreach (var card in ai.Hand) {
            GameState gs = new GameState {
                currentCard = card,
                topCard = topCard,
                hasWildCard = ai.Hand.Any(c => c.isWild),
                hasSpecialCard = ai.Hand.Any(c => c.isSpecial)
            };

            List<DecisionNode> path = new();
            string result = EvaluateTree(root, gs, path);

            Debug.Log($"AI evaluated {card}: {result}");

            if (result == "Play Matching Card" || result == "Play Backup Card") {
                chosenCard = card;
                visitedNodes = path;
                break;
            }
        }

        // 3️⃣ Highlight reasoning path visually
        if (chosenCard != null)
            StartCoroutine(DecisionTreeVisualizer.Instance.HighlightPathCoroutine(visitedNodes, 0.8f));

        // 4️⃣ Fallback if no card is chosen
        if (chosenCard == null) {
            Debug.Log("AI found no playable card. Will draw.");
        }

        return chosenCard;
    }

    private string EvaluateTree(DecisionNode node, GameState state, List<DecisionNode> path) {
        if (node == null) return "Draw Card";

        path.Add(node);

        // Leaf node (has result)
        if (node.result != null)
            return node.result;

        bool condition = node.condition?.Invoke(state) ?? false;
        return EvaluateTree(condition ? node.yes : node.no, state, path);
    }
}
