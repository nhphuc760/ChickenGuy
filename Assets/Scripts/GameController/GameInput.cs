using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameInput : MonoBehaviour
{
    // Start is called before the first frame update
    public static GameInput Ins { get; private set; }
    public event EventHandler OnGamePause;
    private void Awake()
    {
        if(Ins == null)
        {
            Ins = this;
        }else
        {
            Destroy(gameObject);
        }
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnGamePause?.Invoke(this, EventArgs.Empty);
        }
    }
    public Vector2 GetInputMovementNormalize()
    {
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
    }



}
