using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Offline achievements, stored on the phone. The 2015 APK contains no achievement list
/// (only a Google leaderboard), so these were written for this version from what the game tracks.
/// </summary>
public static class Achievements
{
	public enum Stat
	{
		Distance,
		Fireflies,
		RunFireflies,
		Colours,
		Characters,
		Runs
	}

	public class Entry
	{
		public readonly string Id;

		public readonly string Title;

		public readonly string Description;

		public readonly Stat Stat;

		public readonly int Goal;

		public bool Unlocked;

		public Entry(string id, string title, string description, Stat stat, int goal)
		{
			Id = id;
			Title = title;
			Description = description;
			Stat = stat;
			Goal = goal;
		}
	}

	public static readonly Entry[] All =
	{
		new Entry("distance_50", "First Steps", "Run a distance of 50", Stat.Distance, 50),
		new Entry("distance_100", "Into the Woods", "Run a distance of 100", Stat.Distance, 100),
		new Entry("distance_200", "Deep Forest", "Run a distance of 200", Stat.Distance, 200),
		new Entry("distance_300", "No Way Back", "Run a distance of 300", Stat.Distance, 300),
		new Entry("distance_500", "Heart of the Forest", "Run a distance of 500", Stat.Distance, 500),
		new Entry("runs_10", "One More Try", "Finish 10 runs", Stat.Runs, 10),
		new Entry("runs_100", "Forest Regular", "Finish 100 runs", Stat.Runs, 100),
		new Entry("fireflies_50", "Night Light", "Catch 50 fireflies", Stat.Fireflies, 50),
		new Entry("fireflies_250", "Lantern", "Catch 250 fireflies", Stat.Fireflies, 250),
		new Entry("fireflies_1000", "Brighter than Day", "Catch 1000 fireflies", Stat.Fireflies, 1000),
		new Entry("run_fireflies_25", "Bright Run", "Catch 25 fireflies in one run", Stat.RunFireflies, 25),
		new Entry("colours_5", "Rainbow", "Catch a firefly of every colour", Stat.Colours, 5),
		new Entry("characters_1", "New Face", "Unlock a new character", Stat.Characters, 1),
		new Entry("characters_9", "Full House", "Unlock every character", Stat.Characters, 9)
	};

	/// <summary>Unlocked entries the UI still has to announce.</summary>
	public static readonly Queue<Entry> Announcements = new Queue<Entry>();

	private const int ExtraCharacters = 9;

	private static int distance;

	private static int fireflies;

	private static int runFireflies;

	private static int bestRunFireflies;

	private static int colours;

	private static int runs;

	public static int BestDistance
	{
		get { return distance; }
	}

	public static int TotalFireflies
	{
		get { return fireflies; }
	}

	public static int FinishedRuns
	{
		get { return runs; }
	}

	public static int UnlockedCount
	{
		get
		{
			int count = 0;
			foreach (Entry entry in All)
			{
				count += entry.Unlocked ? 1 : 0;
			}
			return count;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	public static void Load()
	{
		distance = PlayerPrefs.GetInt("best_score", 0);
		fireflies = PlayerPrefs.GetInt("stat_fireflies", 0);
		bestRunFireflies = PlayerPrefs.GetInt("stat_run_fireflies", 0);
		colours = PlayerPrefs.GetInt("stat_colours", 0);
		runs = PlayerPrefs.GetInt("stat_runs", 0);
		runFireflies = 0;
		Announcements.Clear();
		foreach (Entry entry in All)
		{
			entry.Unlocked = PlayerPrefs.GetInt(Key(entry), 0) == 1;
		}
		// Distances and characters from before this update count as well.
		Check();
	}

	public static void RunStarted()
	{
		runFireflies = 0;
	}

	public static void DistanceReached(int value)
	{
		if (value > distance)
		{
			distance = value;
			Check();
		}
	}

	/// <param name="value">What the firefly is worth, 1 to 5. Each value has its own colour.</param>
	public static void FireflyCaught(int value)
	{
		fireflies++;
		runFireflies++;
		bestRunFireflies = Mathf.Max(bestRunFireflies, runFireflies);
		colours |= 1 << (value - 1);
		PlayerPrefs.SetInt("stat_fireflies", fireflies);
		PlayerPrefs.SetInt("stat_run_fireflies", bestRunFireflies);
		PlayerPrefs.SetInt("stat_colours", colours);
		Check();
	}

	public static void RunFinished()
	{
		runs++;
		PlayerPrefs.SetInt("stat_runs", runs);
		PlayerPrefs.Save();
		Check();
	}

	public static void CharacterUnlocked()
	{
		Check();
	}

	public static int Progress(Entry entry)
	{
		return entry.Unlocked ? entry.Goal : Mathf.Min(Value(entry.Stat), entry.Goal);
	}

	private static int Value(Stat stat)
	{
		switch (stat)
		{
			case Stat.Distance:
				return distance;
			case Stat.Fireflies:
				return fireflies;
			case Stat.RunFireflies:
				return bestRunFireflies;
			case Stat.Runs:
				return runs;
			case Stat.Colours:
				int seen = 0;
				for (int i = 0; i < 5; i++)
				{
					seen += (colours >> i) & 1;
				}
				return seen;
			default:
				int owned = 0;
				for (int i = 1; i <= ExtraCharacters; i++)
				{
					owned += PlayerPrefs.GetInt("magaz_cell" + i, 0) == 1 ? 1 : 0;
				}
				return owned;
		}
	}

	private static void Check()
	{
		bool changed = false;
		foreach (Entry entry in All)
		{
			if (!entry.Unlocked && Value(entry.Stat) >= entry.Goal)
			{
				entry.Unlocked = true;
				PlayerPrefs.SetInt(Key(entry), 1);
				Announcements.Enqueue(entry);
				changed = true;
			}
		}
		if (changed)
		{
			PlayerPrefs.Save();
		}
	}

	private static string Key(Entry entry)
	{
		return "achievement_" + entry.Id;
	}
}
