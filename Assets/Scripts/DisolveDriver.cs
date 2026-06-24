using UnityEngine;

public class DisolveDriver : MonoBehaviour
{
    public Renderer targetRenderer;
    public string propertyName = "_Disolve_Amount";
    private int propertyID;
    public float duration = 1.5f;
    public bool pingPong = true;

    private float elpased;

    private MaterialPropertyBlock block;

    private void Awake()
    {
        propertyID = Shader.PropertyToID(propertyName);
        block = new MaterialPropertyBlock();

    }

    void Update()
    {
        elpased += Time.deltaTime;
        float amount = pingPong ? Mathf.PingPong(elpased / duration, 1f) : Mathf.Clamp01(elpased / duration);
        targetRenderer.SetPropertyBlock(block);
        block.SetFloat(propertyID, amount);
        targetRenderer.SetPropertyBlock(block);
        // targetRenderer.material.SetFloat(propertyID, amount);
    }
}
