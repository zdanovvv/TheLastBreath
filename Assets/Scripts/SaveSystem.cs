using UnityEngine;

// Menyimpan progres pemain.
// Script ini TIDAK perlu ditempel ke objek apa pun.
public static class SaveSystem
{
    // Daftar chapter, urut. Chapter 1 = Level1, Chapter 2 = Level2.
    // Nanti kalau ada chapter baru, cukup tambah nama scene-nya di sini.
    public static readonly string[] ChapterScenes = { "Level1", "Level2" };

    const string LastKey = "lastChapter";         // chapter terakhir yang dimainkan
    const string UnlockedKey = "unlockedChapter"; // chapter tertinggi yang sudah terbuka

    // Sudah pernah main? (dipakai buat menyalakan tombol Continue)
    public static bool HasSave
    {
        get { return PlayerPrefs.HasKey(LastKey); }
    }

    public static int LastChapter
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt(LastKey, 1), 1, ChapterScenes.Length); }
    }

    public static int UnlockedChapter
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt(UnlockedKey, 1), 1, ChapterScenes.Length); }
    }

    // Nomor chapter (mulai dari 1) -> nama scene
    public static string SceneOf(int chapter)
    {
        int i = Mathf.Clamp(chapter, 1, ChapterScenes.Length) - 1;
        return ChapterScenes[i];
    }

    // Dipanggil GameManager setiap sebuah level dimulai.
    // Kalau scene ini adalah chapter, progres otomatis tersimpan.
    public static void EnterScene(string sceneName)
    {
        for (int i = 0; i < ChapterScenes.Length; i++)
        {
            if (ChapterScenes[i] != sceneName) continue;

            int chapter = i + 1;
            PlayerPrefs.SetInt(LastKey, chapter);

            if (chapter > PlayerPrefs.GetInt(UnlockedKey, 0))
                PlayerPrefs.SetInt(UnlockedKey, chapter);

            PlayerPrefs.Save();
            return;
        }
    }

    // Hapus progres (Mulai dari awal).
    // Sengaja TIDAK pakai DeleteAll supaya pengaturan volume/fullscreen tetap aman.
    public static void ResetAll()
    {
        PlayerPrefs.DeleteKey(LastKey);
        PlayerPrefs.DeleteKey(UnlockedKey);
        PlayerPrefs.Save();
    }
}