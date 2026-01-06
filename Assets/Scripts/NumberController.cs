using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NumberController : MonoBehaviour
{
    [SerializeField] NumberColorData colorData;
    [SerializeField] private TextMeshPro text;
    [SerializeField] private SpriteRenderer sr;

    public int Number
    {
        get => _number;

       set
        {
            int valuePrint = (int)Mathf.Pow(2, value);
            text.SetText(valuePrint.ToString());

            sr.color = colorData.NumberColor[value - 1];

            _number = value;
        }

    }
    private int _number = 1;

    private void Start()
    {
        Number = _number;
    }
}
