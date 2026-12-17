using UnityEngine;



public class AudienceScore : MonoBehaviour
{

    public enum AudienceReaction
    {
        Fown,
        Meh,
        Smile,


    }

    public double score = 0;

    public double GetAudienceScore()
    {
        return score;
    }






    public void ApplyBuff(double value)
    {
        score += value;
    }
    public void ResetScore()
    {
        score = 0;
    }



    public AudienceReaction Judge(int correct, int total)
    {
        //Lord, I am sorry for this is the 2nd If chain in this Project, Please forgive my Sins and allow this Jam to be completed in time dear God. For I owe you, and this team as much
        if (correct == total)
        {
            return AudienceReaction.Smile;
        }
        else if (correct == 0)
        {
            return AudienceReaction.Fown;
        }

        return AudienceReaction.Meh;
    }

}
