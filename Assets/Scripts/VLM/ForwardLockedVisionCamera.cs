using UnityEngine;

// Mantém esta câmera sempre olhando para a frente do corpo, mesmo com a cabeça virada para um alvo.
// Anexe a uma câmera NOVA (não mexe em CentralVisionAux nem nas outras câmeras de debug) e aponte
// VisionStreamer.visionCamera para ela, para que a decisão da VLM não dependa de para onde a cabeça está olhando.
[DisallowMultipleComponent]
public class ForwardLockedVisionCamera : MonoBehaviour
{
    [Tooltip("Referência do corpo: +Z aponta para frente.")]
    public Transform bodyReference;
    [Tooltip("Transform seguido só para a posição (ex: a cabeça, para manter a altura dos olhos). Deixe vazio para manter a posição atual.")]
    public Transform positionReference;

    private void LateUpdate()
    {
        if (bodyReference == null) return;
        if (positionReference != null) transform.position = positionReference.position;

        Vector3 forward = Vector3.ProjectOnPlane(bodyReference.forward, Vector3.up);
        if (forward.sqrMagnitude < 0.000001f) return;
        transform.rotation = Quaternion.LookRotation(forward.normalized, Vector3.up);
    }
}
