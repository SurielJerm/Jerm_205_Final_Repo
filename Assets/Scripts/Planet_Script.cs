using UnityEngine;

public class Planet_Script : MonoBehaviour
{
    public Transform SunPos;
    [SerializeField] float speed = 0f;
    [SerializeField] float radius = 0f;
    [SerializeField] float num = 0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        num += speed;
        float x = SunPos.position.x + radius * Mathf.Cos(num);
        float z = SunPos.position.z + radius * Mathf.Sin(num);
        transform.position = new Vector3(x, 0f, z);
    }
}
