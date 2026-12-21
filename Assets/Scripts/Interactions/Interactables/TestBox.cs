using UnityEngine;

public class TextBox : MonoBehaviour, IInteractable
{
    public string interactionText {get; set;} = "box";

    public void Interact()
    {
        GetComponent<Rigidbody>().AddForce(new Vector3(Random.Range(0.0f, 2.0f), Random.Range(0.0f, 2.0f), Random.Range(0.0f, 2.0f)) * Random.Range(0.0f, 3.0f), ForceMode.Impulse);
    }
}