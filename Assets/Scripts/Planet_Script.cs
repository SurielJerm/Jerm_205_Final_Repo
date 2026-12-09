using UnityEngine;

public class Planet_Script : MonoBehaviour
{
    public UI_Script uiScript;
    public Transform SunPos;
    [SerializeField] float speed = 0f;
    [SerializeField] float radius = 0f;
    [SerializeField] float height;
    [SerializeField] float num = 0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        uiScript = GameObject.FindGameObjectWithTag("UI Manager").GetComponent<UI_Script>();
        height = Random.Range(-5f, 5f);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
       Orbit();
    }

    public void Orbit()
    {
        num += speed;
        float x = SunPos.position.x + radius * Mathf.Cos(num);
        float z = SunPos.position.z + radius * Mathf.Sin(num);
        transform.position = new Vector3(x, height, z);
        
    }
}
