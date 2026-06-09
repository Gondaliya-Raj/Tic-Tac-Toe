using UnityEngine;
using UnityEngine.UI;

public class DynamicTikTak : MonoBehaviour
{
    public GameObject btnprefeb;
    public Transform btnPerent;
    public int boardsize;
    Button[,] buttons;
    public Button Reset;
    bool player;
    public Text display;

    private void Start()
    {
        buttons = new Button[boardsize, boardsize];

        for (int i = 0; i < boardsize; i++)
        {
            for (int j = 0; j < boardsize; j++)
            {
                GameObject game = Instantiate(btnprefeb, btnPerent);
                Button button = game.GetComponent<Button>();
                Text t = button.GetComponentInChildren<Text>();

                buttons[i, j] = button;
                int finali = i;
                int finalj = j;

                Button r = Reset;

                button.onClick.AddListener(() =>
                {
                    buttonclick(finali, finalj);
                    //win();
                });

                r.onClick.AddListener(() =>
                {
                    Restart(finali, finalj);
                });
            }
        }
    }

    void buttonclick(int i, int j)
    {
        Text t = buttons[i, j].GetComponentInChildren<Text>();
        if (t.text != "" || display.text != "")
        {
            return;
        }
        t.text = player ? "O" : "X";
        player = !player;
        win();
        Check();
    }

    private void Restart(int i, int j)
    {
        Text r = buttons[i, j].GetComponentInChildren<Text>();
        r.text = "";
        display.text = "";
    }

    void win()
    {
        for (int i = 0; i < boardsize; i++)
        {
            int X = 0, O = 0, CX = 0, CO = 0;
            for (int j = 0; j < boardsize; j++)
            {
                Text t = buttons[i, j].GetComponentInChildren<Text>();
                Text t2 = buttons[j, i].GetComponentInChildren<Text>();
                if (t.text == "X") X++;
                if (t.text == "O") O++;
                if (t2.text == "X") CX++;
                if (t2.text == "O") CO++;
            }
            if(X == boardsize) display.text = "X Is Win";
            else if(O == boardsize) display.text = "O is Win";
            else if (CX == boardsize) display.text ="x is Win";
            else if (CO == boardsize) display.text = "O is Win";
        }

    }

    void Check()
    {
        int DX = 0, DO = 0,AX=0,AO=0;
        for (int i = 0; i < boardsize; i++)
        {
                Text t3 = buttons[i, boardsize - 1 - i].GetComponentInChildren<Text>();
                Text t4 = buttons[i, i].GetComponentInChildren<Text>();
                if (t3.text == "X") DX++;
                if (t3.text == "O") DO++;
                if (t4.text == "X") AX++;
                if (t4.text == "O") AO++;
        }
        if (DX == boardsize) display.text = "X Is Win";
        if (DO == boardsize) display.text = "O is Win";
        if (AX == boardsize) display.text = "X Is Win";
        if (AO == boardsize) display.text = "O Is Win";

        
    }

}

