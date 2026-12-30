using UnityEngine;

public class ClassicCharacterFramework : MonoBehaviour
{
    public GameObject currentHair;
    public GameObject currentFace;
    public GameObject currentOutfit;

    public Transform hairPoint;
    public Transform facePoint;
    public Transform outfitPoint;

    public void ChangeHair(GameObject hair)
    {
        ReplaceObject(ref currentHair, hair, hairPoint);
    }

    public void ChangeFace(GameObject face)
    {
        ReplaceObject(ref currentFace, face, facePoint);
    }

    public void ChangeOutfit(GameObject outfit)
    {
        ReplaceObject(ref currentOutfit, outfit, outfitPoint);
    }

    private void ReplaceObject(
        ref GameObject current,
        GameObject replacement,
        Transform parent)
    {
        if (replacement == null || parent == null)
            return;

        if (current != null)
            Destroy(current);

        current = Instantiate(
            replacement,
            parent.position,
            parent.rotation,
            parent
        );
    }
}
