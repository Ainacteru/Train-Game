using UnityEngine;

public class DieButton : MonoBehaviour, IInteractable
{
    public string interactionText { get; set; } = "die";

    public void Interact()
    {
        // find main camera, mkay mkay
        GameObject camera = GameObject.Find("PlayerCamera");

        var videoPlayer = camera.AddComponent<UnityEngine.Video.VideoPlayer>();
        videoPlayer.renderMode = UnityEngine.Video.VideoRenderMode.CameraNearPlane;
        videoPlayer.url = "Assets/Videos/train_anim.webm";
        videoPlayer.Play();
    }
}
