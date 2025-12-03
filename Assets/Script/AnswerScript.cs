using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnswerScript : MonoBehaviour
{
    public bool isCorrect = false;
    private bool isEnabled = true;
    public QuizManager quizManager;
    public AudioClip wrongSFX;
    public AudioClip rightSFX;
    public AudioSource audioSource;
    public Animator animator;

    public void Answer()
    {
        if (isEnabled)
        {
            if (isCorrect)
            {
                quizManager.correctCount += 1;
                Debug.Log("Jawaban benar!");
                audioSource.PlayOneShot(rightSFX);
                animator.SetTrigger("correct");
                StartCoroutine(quizManager.MoveQuestion());
            }
            else
            {
                Debug.Log("Jawaban salah!");
                audioSource.PlayOneShot(wrongSFX);
                animator.SetTrigger("wrong");
                StartCoroutine(quizManager.MoveQuestion());
            }
        }
    }

    public void Disable()
    {
        isEnabled = false;
    }

    public void Enable()
    {
        isEnabled = true;
    }
}
