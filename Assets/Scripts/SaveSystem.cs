using UnityEngine;

// Menyimpan progres pemain.
// Script ini TIDAK perlu ditempel ke objek apa pun.
public static class SaveSystem
{
    // Daftar chapter. Tiap chapter berisi urutan scene-nya.
    // Chapter 1 = tutorial (Level1) + level asli (Level2).
    // Chapter baru: tambah satu baris new[] { ... } di bawahnya.
    public static readonly string[][] Chapters =
    {
        new[] { "Level1", "Level2" },
    };

    const string LastKey = "lastScene";            // scene terakhir yang dimainkan
    const string UnlockedKey = "unlockedChapter";  // chapter tertinggi yang sudah terbuka
    const string CompletedKey = "gameCompleted";   // sudah pernah tamat? (1 = ya)

    public static int ChapterCount { get { return Chapters.Length; } }

    // Sudah pernah main? (dipakai buat menyalakan tombol Continue)
    public static bool HasSave
    {
        get { return PlayerPrefs.HasKey(LastKey); }
    }

    // Scene terakhir yang dimainkan (dipakai tombol CONTINUE)
    public static string LastScene
    {
        get
        {
            string s = PlayerPrefs.GetString(LastKey, "");
            // jaga-jaga kalau nama scene sudah tidak ada di daftar
            return ChapterOf(s) > 0 ? s : FirstSceneOf(1);
        }
    }

    // Chapter dari scene terakhir
    public static int LastChapter
    {
        get
        {
            int c = ChapterOf(PlayerPrefs.GetString(LastKey, ""));
            return c > 0 ? c : 1;
        }
    }

    public static int UnlockedChapter
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt(UnlockedKey, 1), 1, Chapters.Length); }
    }

    // Scene pertama sebuah chapter (nomor chapter mulai dari 1)
    public static string FirstSceneOf(int chapter)
    {
        int i = Mathf.Clamp(chapter, 1, Chapters.Length) - 1;
        return Chapters[i][0];
    }

    // Nama lama, tetap ada supaya script lain yang masih memakainya tidak error
    public static string SceneOf(int chapter)
    {
        return FirstSceneOf(chapter);
    }

    // Nomor chapter yang memuat scene ini. 0 kalau bukan scene chapter.
    public static int ChapterOf(string sceneName)
    {
        for (int c = 0; c < Chapters.Length; c++)
            foreach (string s in Chapters[c])
                if (s == sceneName) return c + 1;
        return 0;
    }

    // Dipanggil GameManager setiap sebuah level dimulai.
    public static void EnterScene(string sceneName)
    {
        int chapter = ChapterOf(sceneName);
        if (chapter == 0) return;   // bukan scene chapter (menu, story, game over)

        PlayerPrefs.SetString(LastKey, sceneName);

        if (chapter > PlayerPrefs.GetInt(UnlockedKey, 0))
            PlayerPrefs.SetInt(UnlockedKey, chapter);

        PlayerPrefs.Save();
    }

    // Sudah pernah menamatkan game? (dipakai main menu: bara merah -> asap abu-abu)
    public static bool GameCompleted
    {
        get { return PlayerPrefs.GetInt(CompletedKey, 0) == 1; }
    }

    // Dipanggil GameManager saat level terakhir selesai
    public static void MarkCompleted()
    {
        PlayerPrefs.SetInt(CompletedKey, 1);
        PlayerPrefs.Save();
    }

    // Hapus progres (Mulai dari awal).
    // Sengaja TIDAK pakai DeleteAll supaya pengaturan volume/fullscreen tetap aman.
    // Status "sudah tamat" juga sengaja TIDAK dihapus: menu tetap berasap setelah NEW GAME.
    // Kalau mau ikut direset, tambahkan: PlayerPrefs.DeleteKey(CompletedKey);
    public static void ResetAll()
    {
        PlayerPrefs.DeleteKey(LastKey);
        PlayerPrefs.DeleteKey(UnlockedKey);
        PlayerPrefs.Save();
    }
}