using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Question
{
    [TextAreaAttribute]
    public string questionText;
    public List<string> options;
    public int correctAnswerIndex;
}
