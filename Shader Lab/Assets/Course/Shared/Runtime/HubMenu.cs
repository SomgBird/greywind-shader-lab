using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using static Greywind.LabUI;

namespace Greywind
{
    public sealed class HubMenu : MonoBehaviour
    {
        public TextAsset catalog;
        const int PageSize = 7;
        int page;
        LessonCatalog lessons;
        RectTransform root;
        Transform list;

        void Start()
        {
            lessons = JsonUtility.FromJson<LessonCatalog>(catalog.text);
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule))
                .transform.SetParent(transform, false);
            root = Surface(transform);
            Label(root, "GREYWIND    /    SHADER LAB", 56, 32, 720, 36, 20, Sand, true);
            Label(root, "Лаборатория графики", 54, 73, 760, 62, 46, Paper, true);
            Label(root, "26 занятий     /     96 часов", 860, 84, 364, 40, 21, Mist, false, TextAnchor.MiddleRight);
            Panel(root, Slate, 56, 162, 404, 514);
            Panel(root, Sand, 56, 162, 404, 5);
            Panel(root, new Color32(71, 96, 104, 255), 84, 450, 348, 2);
            Label(root, "S01     /     СТАРТ", 84, 188, 352, 36, 18, Sand, true);
            Label(root, "A / B", 324, 188, 108, 36, 18, Mist, true, TextAnchor.MiddleRight);
            Label(root, "Калибровка", 83, 226, 352, 52, 34, Paper, true);
            Label(root, "Сравните блеск куба и рюкзака.\nНажмите C дважды для прогулки.", 84, 284, 360, 62, 20, Mist);
            Button(root, "Открыть стенд", 84, 368, 348, 54, OpenCalibration);
            Label(root, "C   камера     WASD   движение\nПКМ   орбита     Пробел   прыжок\n1 / 2   A / B     P   пауза     .   шаг\nF5   запись     F6   повтор\nF9   кадр без панели     H   панель\nR   сброс     Esc   меню", 84, 442, 358, 210, 19, Paper);
            DrawPage(0);
            if (!Application.isEditor && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-greywind-export") >= 0)
                OpenCalibration();
        }

        public void OpenCalibration() => SceneManager.LoadScene(LessonCatalog.Calibration);

        public void DrawPage(int next)
        {
            if (list) { list.gameObject.SetActive(false); Destroy(list.gameObject); }
            int count = (lessons.entries.Count + PageSize - 1) / PageSize;
            page = (next + count) % count;
            list = Panel(root, Color.clear, 500, 162, 724, 514).transform;
            Label(list, "ПРОГРАММА", 0, 0, 480, 34, 18, Mist, true);
            Label(list, $"{page + 1}   /   {count}", 546, 0, 80, 34, 18, Paper);
            Button(list, "<", 634, 0, 40, 34, () => DrawPage(page - 1));
            Button(list, ">", 684, 0, 40, 34, () => DrawPage(page + 1));
            for (int i = 0; i < PageSize && page * PageSize + i < lessons.entries.Count; i++)
            {
                var e = lessons.entries[page * PageSize + i];
                int y = 52 + i * 65;
                Panel(list, Slate, 0, y, 724, 2);
                Label(list, e.id, 0, y + 4, 56, 52, 19, Sand, true);
                Label(list, e.title, 66, y + 3, 460, 32, 20, Paper, true);
                Label(list, e.sheet, 66, y + 32, 460, 28, 16, Mist);
                Label(list, e.duration, 534, y + 4, 72, 52, 18, Paper);
                if (e.Available) Button(list, "Войти", 622, y + 12, 102, 40, e.Open);
                else Label(list, "План", 622, y + 4, 102, 52, 18, Mist, false, TextAnchor.MiddleCenter);
            }
        }
    }
}
