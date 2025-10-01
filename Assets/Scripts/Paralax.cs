using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Paralax : MonoBehaviour
{
    [SerializeField] Material backGround;
    [SerializeField] float speed = 0.1f;
    private void Awake()
    {
        if(backGround == null)
        {
            backGround = GetComponent<MeshRenderer>().material;
        }
    }
    private void Update()
    {
        backGround.mainTextureOffset += new Vector2(0, -speed * Time.deltaTime);
    }
}
