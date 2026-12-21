using System.Collections.Generic;
using UnityEngine;

public class CurMarkStackUI : MonoBehaviour
{
    public GameObject markUIPrefab;

    [SerializeField] private ElementMarkContainer elementMarkContainer;
    [SerializeField] private List<ElementIconPair> elementIconPairs = new();

    private void OnEnable()
    {
        elementMarkContainer.OnMarksChanged += HandlaMarkChanged;
        RefeshUI();
    }

    private void OnDisable()
    {
        elementMarkContainer.OnMarksChanged -= HandlaMarkChanged;
    }

    private void HandlaMarkChanged(BattleSide side)
    {
        RefeshUI();
    }

    private void RefeshUI()
    {
        for(int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }

        foreach (ElementMark mark in elementMarkContainer.ActiveMarks)
        {
            if (mark.StackCount <= 0) continue;
            GameObject markUI = Instantiate(markUIPrefab, transform);
            MarkUI markUIComponent = markUI.GetComponent<MarkUI>();
            markUIComponent.SetMarkInfo(GetIcon(mark.element), mark.StackCount);
        }
    }

    private Sprite GetIcon(ElementType element)
    {
        foreach (ElementIconPair pair in elementIconPairs)
        {
            if (pair.element == element) return pair.icon;
        }
        Debug.LogWarning($"No icon found for element: {element}");
        return null;
    }
}