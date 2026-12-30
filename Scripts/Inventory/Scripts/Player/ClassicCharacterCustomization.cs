using UnityEngine;

public class ClassicCharacterCustomization : MonoBehaviour
{
    public Transform hairPosition;
    public Transform facePosition;

    private GameObject currentHair;
    private GameObject currentFace;

    public void SetHair(GameObject hair)
    {
        if (currentHair != null)
            Destroy(currentHair);

        currentHair = Instantiate(
            hair,
            hairPosition.position,
            hairPosition.rotation,
            hairPosition
        );
    }

    public void SetFace(GameObject face)
    {
        if (currentFace != null)
            Destroy(currentFace);

        currentFace = Instantiate(
            face,
            facePosition.position,
            facePosition.rotation,
            facePosition
        );
    }
}
