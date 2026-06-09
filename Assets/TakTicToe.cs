using UnityEngine;
using UnityEngine.UI;

public class TakTicToe : MonoBehaviour
{
    public Button[] buttons;
    public Button Reset;
    public bool a = true;
    public Text display;

    private void Start()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            Button b = buttons[i];
            Text t = b.GetComponentInChildren<Text>();
            //t.text = i.ToString();
            Button r = Reset;
            int Max = i;
            //t.text = "";
            b.onClick.AddListener(() =>
            {
                //t.text = "+";
                clickbutton(Max);
                wincheck();
            });
            r.onClick.AddListener(() =>
            {
                Restart(Max);
            });
        }
    }

    private void clickbutton(int pos)
    {
        Text t = buttons[pos].GetComponentInChildren<Text>();

        if (t.text != "" || display.text != "")
        {
            return;
        }
        t.text = a ? "O" : "X";
        a = !a;
    }

    private void Restart(int arg)
    {
        Text r = buttons[arg].GetComponentInChildren<Text>();
        r.text = "";
        display.text = "";
    }

    void wincheck()
    {
        if ((check(0, 1, 2) || check(3, 4, 5) || check(6, 7, 8) || check(0, 3, 6) ||
            check(1, 4, 7) || check(2, 5, 8) || check(0, 4, 8) || check(6, 4, 2)))
        {
            if (a)
            {
                display.text = "X Is Win";
            }
            else
            {
                display.text = "O is Win";
            }
        }

    }

    bool check(int a, int b, int c)
    {
        Text t1 = buttons[a].GetComponentInChildren<Text>();
        Text t2 = buttons[b].GetComponentInChildren<Text>();
        Text t3 = buttons[c].GetComponentInChildren<Text>();
        return t1.text != "" && t1.text == t2.text && t2.text == t3.text;
    }

}

