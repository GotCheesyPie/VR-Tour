using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class QuizManager : MonoBehaviour
{
    public int questionsGivenCount;
    public List<Question> questions = new List<Question>();
    public List<Question> removedQuestions = new List<Question>();
    public GameObject[] options;
    public int currentNum = 0;
    public Question currentQuestion;
    public TMP_Text questionText;
    public TMP_Text numText;
    public TMP_Text clickText;
    public int correctCount = 0;
    private int currentIndex = 0;
    void Awake()
    {
        InitiateQuiz();
    }

    public void InitiateQuiz()
    {
        correctCount = 0;
        currentNum = 0;
        int count = removedQuestions.Count;
        for(int i = 0; i < count; i++)
        {
            questions.Add(removedQuestions[0]);
            removedQuestions.RemoveAt(0);
        }
        for (int i = 0; i < options.Length; i++)
        {
            options[i].SetActive(true);
        }
        GenerateQuestion();
    }

    void GenerateQuestion()
    {
        currentIndex = Random.Range(0, questions.Count);
        currentNum += 1;
        if(currentNum <= questionsGivenCount)
        {
            currentQuestion = questions[currentIndex];
            questionText.text = currentQuestion.questionText;
            numText.text = "Nomor " + currentNum.ToString();
            SetAnswers();
        }
        else
        {
            questionText.text = "Selamat anda telah menyelesaikan kuis kali ini dengan ";
            int acc = correctCount * 100 / questionsGivenCount;
            // Debug.Log(acc + " " + questionsGivenCount + " " + correctCount);
            questionText.text += "nilai " + acc.ToString() + "%";
            numText.text = "SELAMAT!";
            for (int i = 0; i < options.Length; i++)
            {
                options[i].SetActive(false);
            }
        }
    }

    void SetAnswers()
    {
        for (int i = 0; i < options.Length; i++)
        {
            options[i].GetComponent<AnswerScript>().isCorrect = false;
            options[i].GetComponentInChildren<TMP_Text>().text = currentQuestion.options[i];
            options[i].GetComponent<AnswerScript>().Enable();

            if(currentQuestion.correctAnswerIndex == i)
            {
                options[i].GetComponent<AnswerScript>().isCorrect = true;
            }
        }
    }

    public IEnumerator MoveQuestion()
    {
        for (int i = 0; i < options.Length; i++)
        {
            options[i].GetComponent<AnswerScript>().Disable();
        }
        yield return new WaitForSeconds(1.2f);
        removedQuestions.Add(currentQuestion);
        questions.RemoveAt(currentIndex);
        GenerateQuestion();
    }

    private void Update() 
    {
        clickText.text = "akurasi: " + correctCount.ToString() + "/" + questionsGivenCount.ToString();
    }
}
