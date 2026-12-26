using UnityEngine;
using UnityEngine.UI;

public class DigitalRoot : MonoBehaviour
{
    [SerializeField] Text numberText;
    [SerializeField] Text scoreText;
    [SerializeField] Text bestText;
    [SerializeField] Text resultText;

    int number;
    int score;
    int best;

    void Start()
    {
        best = PlayerPrefs.GetInt("Best");
        NextNumber();
    }

    void NextNumber()
    {
        number = Random.Range(100000000, 1000000000);
        numberText.text = number.ToString("### ### ###");
        scoreText.text = score.ToString();
        bestText.text = best.ToString();
    }

    static int Root(int n)
    {
        while (n >= 10)
        {
            int sum = 0;
            while (n > 0)
            {
                sum += n % 10;
                n /= 10;
            }
            n = sum;
        }
        return n;
    }

    public void Answer(bool even)
    {
        int root = Root(number);
        bool correct = (root % 2 == 0) == even;
        score = correct ? score + 1 : 0;
        if (score > best)
        {
            best = score;
            PlayerPrefs.SetInt("Best", best);
            PlayerPrefs.Save();
        }

        string message = correct ? "Верно!" : "Ошибка.";
        resultText.text = $"{message}   У числа {number:### ### ###} корень {root}.";
        NextNumber();
    }
}
