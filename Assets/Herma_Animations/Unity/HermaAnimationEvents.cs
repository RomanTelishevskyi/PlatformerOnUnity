// Receives the AnimationEvents baked by HermaAnimationImporter ("with events").
// Add to the GameObject that has the Animator + SpriteRenderer, then hook up your
// damage / hit-stop / sound / VFX in the inspector or by subscribing in code.
using UnityEngine;
using UnityEngine.Events;

public class HermaAnimationEvents : MonoBehaviour
{
    public UnityEvent onHit = new UnityEvent();
    public UnityEvent onFootstep = new UnityEvent();

    public void OnHit() { onHit.Invoke(); }
    public void OnFootstep() { onFootstep.Invoke(); }
}
