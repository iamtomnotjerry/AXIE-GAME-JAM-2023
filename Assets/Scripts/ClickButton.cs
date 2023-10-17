using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ClickButton : MonoBehaviour
{
    [SerializeField] private Image _img;
    [SerializeField] private Sprite _default, _pressed;
    [SerializeField] private AudioClip _uncompressClip;
    [SerializeField] private AudioSource _source;
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _img.sprite = _pressed;
            _source.PlayOneShot(_uncompressClip);
        }
        if (Input.GetMouseButtonUp(0))
        {
            _img.sprite = _default;
        }
    }
}
