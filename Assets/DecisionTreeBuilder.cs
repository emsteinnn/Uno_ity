using System;
using System.Collections.Generic;
using UnityEngine;

public enum QuestionID
{
    ColorVsNumber,
    WildNowOrLater,
    SpecialVsNormal
}

public struct QuestionOption
{
    public QuestionID id;
    public bool preferFirstOption;

    public QuestionOption(QuestionID id, bool preferFirstOption)
    {
        this.id = id;
        this.preferFirstOption = preferFirstOption;
    }
}

public class DecisionNode
{
    public string label;
    public Func<GameState, bool> condition;
    public DecisionNode yes;
    public DecisionNode no;
    public string result; // optional: use for leaf nodes
}

public class GameState
{
    public Card currentCard;
    public Card topCard;
    public bool hasWildCard;
    public bool hasSpecialCard;
}


public static class DecisionTreeBuilder
{
    public static DecisionNode BuildTree(List<QuestionOption> options)
    {
        if (options.Count != 3)
        {
            Debug.LogError("Expected 3 training options, got: " + options.Count);
            return null;
        }

        // Apply ordering from student
        DecisionNode root = CreateNode(options[0]);
        DecisionNode midA = CreateNode(options[1]);
        DecisionNode midB = CreateNode(options[2]);

        // Build tree structure:
        // Root → Yes → midA
        //      → No  → midB
        root.yes = midA;
        root.no = midB;

        // Leaf results (these could be swapped/customized later)
        midA.yes = new DecisionNode { result = "Play Matching Card" };
        midA.no = new DecisionNode { result = "Play Backup Card" };
        midB.yes = new DecisionNode { result = "Save Card" };
        midB.no = new DecisionNode { result = "Draw Card" };

        return root;
    }

    private static DecisionNode CreateNode(QuestionOption option)
    {
        switch (option.id)
        {
            case QuestionID.ColorVsNumber:
                return new DecisionNode
                {
                    label = option.preferFirstOption ? "Color Match?" : "Number Match?",
                    condition = (g) => option.preferFirstOption
                        ? g.currentCard.Color == g.topCard.Color
                        : g.currentCard.Number == g.topCard.Number
                };

            case QuestionID.WildNowOrLater:
                return new DecisionNode
                {
                    label = "Is Wild Card?",
                    condition = (g) => g.currentCard.isWild
                };

            case QuestionID.SpecialVsNormal:
                return new DecisionNode
                {
                    label = "Is Special Card?",
                    condition = (g) => g.currentCard.isSpecial
                };

            default:
                throw new Exception("Unhandled QuestionID: " + option.id);
        }
    }
}

