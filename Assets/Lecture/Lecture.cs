using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Lecture : MonoBehaviour
{

    /*
        * * *
        * * *
        * * *
     */

    public GameObject buttonPrefab;
    public Transform buttonParent;
    public Text winText;
    public int boardSize;
    Button[,] buttons;
    bool isXPlayerTurn;

    private void Start()
    {
        buttons = new Button[boardSize, boardSize];
        for (int i = 0; i < boardSize; i++)
        {
            for (int j = 0; j < boardSize; j++)
            {
                GameObject gameObject = Instantiate(buttonPrefab, buttonParent);
                Button button = gameObject.GetComponent<Button>();
                Text t = button.GetComponentInChildren<Text>();

                buttons[i, j] = button;
                int finalI = i;
                int finalJ = j;

                button.onClick.AddListener(() =>
                {
                    buttonClick(finalI, finalJ);
                });
            }
        }
    }

    void buttonClick(int i, int j)
    {
        Text t = buttons[i, j].GetComponentInChildren<Text>();
        t.text = isXPlayerTurn ? "X" : "0";
        isXPlayerTurn = !isXPlayerTurn;
        winCheck();
    }

    void winCheck()
    {
        // way-1
        //// row
        //for (int i = 0; i < boardSize; i++)
        //{
        //    Text t1 = buttons[i, 0].GetComponentInChildren<Text>();
        //    Text t2 = buttons[i, 1].GetComponentInChildren<Text>();
        //    Text t3 = buttons[i, 2].GetComponentInChildren<Text>();
        //    if (t1.text != "" && t1.text == t2.text && t2.text == t3.text)
        //    {
        //        winText.text = t1.text + " win";
        //        return;
        //    }
        //}
        //// column
        //for (int i = 0; i < boardSize; i++)
        //{
        //    Text t1 = buttons[0, i].GetComponentInChildren<Text>();
        //    Text t2 = buttons[1, i].GetComponentInChildren<Text>();
        //    Text t3 = buttons[2, i].GetComponentInChildren<Text>();
        //    if (t1.text != "" && t1.text == t2.text && t2.text == t3.text)
        //    {
        //        winText.text = t1.text + " win";
        //        return;
        //    }
        //}

        // way-2
        for (int i = 0; i < boardSize; i++)
        {
            int countX = 0, count0 = 0, countXC = 0, count0C = 0;
            for (int j = 0; j < boardSize; j++)
            {
                Text t = buttons[i, j].GetComponentInChildren<Text>();
                Text t2 = buttons[j, i].GetComponentInChildren<Text>();
                if (t.text == "0") count0++;
                if (t.text == "X") countX++;
                if (t2.text == "0") count0C++;
                if (t2.text == "X") countXC++;
            }
            if (countX == boardSize) winText.text = "X is WIN";
            else if (count0 == boardSize) winText.text = "0 is WIN";
            else if (count0C == boardSize) winText.text = "o is WIN";
            else if (countXC == boardSize) winText.text = "X is WIN";
        }
    }

}
