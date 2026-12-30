
// File: Assets/Frameworks/Character/ClassicCharacterFramework.cs

using UnityEngine;
using System.Collections.Generic;

public class ClassicCharacterFramework : MonoBehaviour
{
    [Header("Character Parts")]
    public Transform hairPoint;
    public Transform facePoint;
    public Transform outfitPoint;

    [Header("Available Customizations")]
    public List<GameObject> hairOptions = new List<GameObject>();
    public List<GameObject> faceOptions = new List<GameObject>();
    public List<GameObject> outfitOptions = new List<GameObject>();

    private GameObject currentHair;
    private GameObject currentFace;
    private GameObject currentOutfit;

    public void SelectHair(int index)
    {
        currentHair = ChangePart(
            hairOptions, index, hairPoint, currentHair
        );
    }

    public void SelectFace(int index)
    {
        currentFace = ChangePart(
            faceOptions, index, facePoint, currentFace
        );
    }

    public void SelectOutfit(int index)
    {
        currentOutfit = ChangePart(
            outfitOptions, index, outfitPoint, currentOutfit
        );
    }

    private GameObject ChangePart(
        List<GameObject> options,
        int index,
        Transform parent,
        GameObject current
    )
    {
        if (parent == null || index < 0 || index >= options.Count)
            return current;

        GameObject prefab = options[index];

        if (prefab == null)
            return current;

        if (current != null)
            Destroy(current);

        return Instantiate(prefab, parent);
    }

    public void ResetCharacter()
    {
        if (currentHair != null)
            Destroy(currentHair);

        if (currentFace != null)
            Destroy(currentFace);

        if (currentOutfit != null)
            Destroy(currentOutfit);

        currentHair = null;
        currentFace = null;
        currentOutfit = null;
    }
}
