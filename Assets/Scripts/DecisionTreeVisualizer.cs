using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DecisionTreeVisualizer : MonoBehaviour
{
    public static DecisionTreeVisualizer Instance;

    [Header("Assign in Inspector")]
    public GameObject nodePrefab;
    public RectTransform container;
    public Color normalColor = Color.white;
    public Color activeColor = Color.yellow;
    public Color resultColor = Color.green;
    public float horizontalSpacing = 250f;
    public float verticalSpacing = 120f;

    private Dictionary<DecisionNode, GameObject> nodeObjects = new();

    void Awake() {
        Instance = this;
    }

    public void DrawTree(DecisionNode root)
    {
        foreach (Transform child in container)
            Destroy(child.gameObject);

        nodeObjects.Clear();

        if (root != null)
            DrawNode(root, 0, 0, null);
    }

    private float DrawNode(DecisionNode node, int depth, float offsetX, GameObject parentObj)
    {
        if (node == null) return 0;

        float leftWidth = DrawNode(node.yes, depth + 1, offsetX, null);
        float rightWidth = DrawNode(node.no, depth + 1, offsetX + leftWidth + horizontalSpacing, null);

        float totalWidth = Mathf.Max(200f, leftWidth + rightWidth);
        float x = offsetX + totalWidth / 2f;
        float y = -depth * verticalSpacing;

        GameObject obj = Instantiate(nodePrefab, container);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(x, y);


        TMP_Text label = obj.GetComponentInChildren<TMP_Text>();
        label.text = node.label ?? node.result;
        label.color = Color.black;

        // Highlight leaf/result nodes with a distinct color
        Image img = obj.GetComponent<Image>();
        if (node.result != null)
            img.color = resultColor;
        else
            img.color = normalColor;

        nodeObjects[node] = obj;

        // Connect to parent with line
        if (parentObj != null)
        {
            GameObject lineObj = new GameObject("Line", typeof(RectTransform), typeof(UILineConnector));
            lineObj.transform.SetParent(container, false);
            UILineConnector connector = lineObj.GetComponent<UILineConnector>();
            connector.start = parentObj.GetComponent<RectTransform>();
            connector.end = rt;
            connector.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            connector.thickness = 3f;
            connector.UpdatePosition();
        }

        DrawNode(node.yes, depth + 1, offsetX, obj);
        DrawNode(node.no, depth + 1, offsetX + leftWidth + horizontalSpacing, obj);

        return totalWidth;
    }

    public IEnumerator HighlightPathCoroutine(List<DecisionNode> path, float delay = 0.5f)
    {
        foreach (var kv in nodeObjects)
            kv.Value.GetComponent<Image>().color = normalColor;

        foreach (var node in path)
        {
            if (nodeObjects.ContainsKey(node))
            {
                var obj = nodeObjects[node];
                obj.GetComponent<Image>().color = activeColor;

                foreach (Transform child in container)
                {
                    var line = child.GetComponent<UILineConnector>();
                    if (line != null && 
                       (line.start == obj.GetComponent<RectTransform>() || line.end == obj.GetComponent<RectTransform>()))
                        line.color = Color.yellow;
                }

                yield return new WaitForSeconds(delay);
            }
        }
    }
}
