using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

public class AtlasController : MonoBehaviour
{
    [SerializeField] SpriteAtlas atlas;
    [SerializeField] string spriteNamer;
    private void Start()
    {
        GetComponent<Image>().sprite = atlas.GetSprite(spriteNamer);
    }
   
}
