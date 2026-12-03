using UnityEngine;

public class GameCenter
{
	public static bool SignIn()
	{
		return false;
	}

	public static void ShowAhievements()
	{
		Debug.Log("Game Center Achievement is not implemented");
	}

	public static void ShowLeaderboard()
	{
		Debug.Log("Game Center Leaderboard is not implemented");
	}

	public static bool IsGameCenterAvailable()
	{
		return false;
	}

	public static void ReportScore(int score, string sCategory)
	{
	}

	public static void SubmitAchievement(string id, float percent)
	{
	}

	public static void ResetAchievement()
	{
	}

	public static bool GetScores(string category, int count)
	{
		return false;
	}

	public static string GetScoreResult()
	{
		return string.Empty;
	}
}
