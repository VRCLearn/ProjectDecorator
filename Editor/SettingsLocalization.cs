// Copyright (c) 2026 VRCLearn.
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.ProjectDecorator.Editor
{
    internal enum SettingsLanguage
    {
        Auto,
        English,
        Japanese,
        Korean,
        TraditionalChinese,
        SimplifiedChinese
    }

    [InitializeOnLoad]
    internal static class SettingsLocalization
    {
        private const string PreferenceKey = "com.vrclearn.unitydecorator.language";
        private const string LanguageListeners = PreferenceKey + ".listeners";
        private static readonly string[] LanguageCodes = { "auto", "en-US", "ja-JP", "ko-KR", "zh-TW", "zh-CN" };
        internal static readonly string[] LanguageNames = { "Auto", "English", "日本語", "한국어", "繁體中文", "简体中文" };

        private static readonly Dictionary<string, string[]> Translations = new Dictionary<string, string[]>
        {
            { "Alt + Click", new[] { "Alt + クリック", "Alt + 클릭", "Alt + 按一下", "Alt + 单击" } },
            { "Expand or Collapse", new[] { "展開／折りたたみ", "펼치기 또는 접기", "展開或收合", "展开或折叠" } },
            { "Isolate Branch", new[] { "対象の枝のみ展開", "선택한 분기만 펼치기", "單獨展開分支", "单独展开分支" } },
            { "Collapse All Branches", new[] { "すべて折りたたむ", "모두 접기", "全部收合", "全部折叠" } },
            { "Language", new[] { "言語", "언어", "語言", "语言" } },
            { "Restore Default Settings", new[] { "既定の設定に戻す", "기본 설정 복원", "恢復預設設定", "恢复默认设置" } },
            { "Restore", new[] { "元に戻す", "복원", "恢復", "恢复" } },
            { "Restore Defaults", new[] { "既定に戻す", "기본값 복원", "恢復預設", "恢复默认" } },
            { "No settings to reset", new[] { "リセットできる設定はありません", "초기화할 설정이 없습니다", "沒有可重設的設定", "暂无可重置的设置" } },
            { "Check for Updates", new[] { "更新を確認", "업데이트 확인", "檢查更新", "检查更新" } },
            { "Checking…", new[] { "確認中…", "확인 중…", "檢查中…", "检查中…" } },
            { "Open Release", new[] { "リリースを開く", "릴리스 열기", "開啟發行頁", "打开发布页" } },
            { "No public release", new[] { "公開版なし", "공개 버전 없음", "無公開版本", "无公开版本" } },
            { "Access limited", new[] { "アクセス制限", "접근 제한", "存取受限", "访问受限" } },
            { "Check failed", new[] { "確認失敗", "확인 실패", "檢查失敗", "检查失败" } },
            { "Unknown version", new[] { "バージョン不明", "버전 알 수 없음", "版本未知", "版本未知" } },
            { "Local is newer", new[] { "ローカル版が新しい", "로컬 버전이 최신", "本機版本較新", "本地版本较新" } },
            { "Up to date", new[] { "最新版です", "최신 버전", "已是最新版", "已是最新版" } },
            { "Installed Tools", new[] { "インストール済みツール", "설치된 도구", "已安裝的工具", "已安装的工具" } },
            { "GitHub Repository", new[] { "GitHub リポジトリ", "GitHub 저장소", "GitHub 儲存庫", "GitHub 仓库" } },
            { "General", new[] { "一般", "일반", "一般", "常规" } },
            { "Visual", new[] { "外観", "모양", "外觀", "外观" } },
            { "Icons", new[] { "アイコン", "아이콘", "圖示", "图标" } },
            { "Folder Color", new[] { "フォルダーの色", "폴더 색상", "資料夾色彩", "文件夹颜色" } },
            { "Star", new[] { "星", "별", "星形", "五角星" } },
            { "Clear Color", new[] { "色をクリア", "색상 지우기", "清除色彩", "清除颜色" } },
            { "Add Color…", new[] { "色を追加…", "색 추가…", "新增色彩…", "添加颜色…" } },
            { "Choose Project Icon…", new[] { "プロジェクトのアイコンを選択…", "프로젝트 아이콘 선택…", "選擇專案圖示…", "选择项目图标…" } },
            { "Remove from Palette", new[] { "パレットから削除", "팔레트에서 제거", "從面板移除", "从面板移除" } },
            { "Remove", new[] { "削除", "제거", "移除", "移除" } },
            { "Cancel", new[] { "キャンセル", "취소", "取消", "取消" } },
            { "Default Icon", new[] { "既定のアイコン", "기본 아이콘", "預設圖示", "默认图标" } },
            { "Project Tree", new[] { "プロジェクトツリー", "프로젝트 트리", "專案樹狀檢視", "项目树" } },
            { "Automatic Folder Icons", new[] { "フォルダーアイコンの自動設定", "자동 폴더 아이콘", "自動資料夾圖示", "自动文件夹图标" } },
            { "Show Content Types", new[] { "内容の種類を表示", "콘텐츠 유형 표시", "顯示內容類型", "显示内容类型" } },
            { "Two-Line Grid Names", new[] { "グリッド名を2行で表示", "그리드 이름 두 줄 표시", "網格名稱顯示兩行", "网格名称显示两行" } },
            { "Hierarchy Lines", new[] { "階層線", "계층 구조 선", "階層連接線", "层级连接线" } },
            { "Line Color", new[] { "線の色", "선 색상", "線條顏色", "线条颜色" } },
            { "Direct Branches", new[] { "親子の接続線", "부모와 자식 연결선", "父子連線", "父子连线" } },
            { "Ancestor Lines", new[] { "上位階層の線", "상위 계층 선", "上層引導線", "上层引导线" } },
            { "Horizontal Lines", new[] { "横線を表示", "가로선 표시", "顯示橫線", "显示横线" } },
            { "Solid", new[] { "実線", "실선", "實線", "实线" } },
            { "Dashed", new[] { "破線", "파선", "虛線", "虚线" } },
            { "Dotted", new[] { "点線", "점선", "點線", "点线" } },
            { "Folder Shortcuts", new[] { "フォルダーショートカット", "폴더 단축키", "資料夾快捷鍵", "文件夹快捷键" } },
            { "Enable Folder Shortcuts", new[] { "フォルダーショートカットを有効化", "폴더 단축키 사용", "啟用資料夾快捷鍵", "启用文件夹快捷键" } },
            { "Show", new[] { "表示", "표시", "顯示", "显示" } },
            { "Decorate Folder", new[] { "フォルダーの装飾", "폴더 꾸미기", "裝飾資料夾", "装饰文件夹" } },
            { "Folder Icon", new[] { "フォルダーアイコン", "폴더 아이콘", "資料夾圖示", "文件夹图标" } },
            { "Project Settings", new[] { "Project 設定", "Project 설정", "Project 設定", "Project 设置" } },
            { "Restore the default settings for {0}? Your data, language and other tools’ settings will be kept.", new[] { "{0} の設定を既定に戻しますか？データ、言語、他のツールの設定は保持されます。", "{0} 설정을 기본값으로 복원할까요? 데이터, 언어 및 다른 도구의 설정은 유지됩니다.", "要恢復 {0} 的預設設定嗎？將保留個人資料、語言和其他工具的設定。", "要恢复 {0} 的默认设置吗？将保留个人数据、语言和其他工具的设置。" } },
            { "Personal project settings", new[] { "プロジェクトごとの個人設定", "프로젝트별 개인 설정", "專案個人設定", "项目个人设置" } },
            { "Folder Decorations", new[] { "フォルダー装飾", "폴더 꾸미기", "資料夾裝飾", "文件夹装饰" } },
            { "Enable Folder Decorations", new[] { "フォルダー装飾を有効化", "폴더 꾸미기 활성화", "啟用資料夾裝飾", "启用文件夹装饰" } },
            { "Alternating Tree Row Backgrounds", new[] { "ツリー行の交互背景", "트리 행 교차 배경", "樹狀列交替背景", "树状行交替背景" } },
            { "Show Bookmark Names", new[] { "ブックマーク名を表示", "즐겨찾기 이름 표시", "顯示收藏名稱", "显示收藏名称" } },
            { "Folder Bookmarks", new[] { "フォルダーのブックマーク", "폴더 북마크", "資料夾書籤", "文件夹收藏" } },
            { "Show Navigation Bar", new[] { "ナビゲーションバーを表示", "탐색 표시줄 표시", "顯示導覽列", "显示导航栏" } },
            { "Drag folders to the Project toolbar to bookmark them. Drag bookmarks to reorder.", new[] { "フォルダーを Project ツールバーにドラッグして登録し、ドラッグで並べ替えます。", "폴더를 프로젝트 도구 모음으로 드래그하여 추가하세요. 북마크를 드래그하여 순서를 바꿀 수 있습니다.", "將資料夾拖到 Project 工具列即可加入書籤，拖動書籤可排序。", "将文件夹拖到 Project 工具栏即可收藏，拖动收藏项可排序。" } },
            { "Back", new[] { "戻る", "뒤로", "上一頁", "后退" } },
            { "Forward", new[] { "進む", "앞으로", "下一頁", "前进" } },
            { "Search Project", new[] { "プロジェクトを検索", "프로젝트 검색", "搜尋專案", "搜索项目" } },
            { "Open Folder", new[] { "フォルダーを開く", "폴더 열기", "開啟資料夾", "打开文件夹" } },
            { "Add Bookmark", new[] { "ブックマークを追加", "즐겨찾기 추가", "新增收藏", "添加收藏" } },
            { "Move Bookmark", new[] { "ブックマークを移動", "즐겨찾기 이동", "移動收藏", "移动收藏" } },
            { "Remove Bookmark", new[] { "ブックマークを削除", "북마크 삭제", "移除書籤", "取消收藏" } },
            { "Missing folder", new[] { "フォルダーが見つかりません", "누락된 폴더", "遺失的資料夾", "文件夹已丢失" } },
            { "No matching folders", new[] { "一致するフォルダーはありません", "일치하는 폴더가 없습니다", "沒有符合的資料夾", "没有匹配的文件夹" } },
            { "Hold Alt to color the tree region", new[] { "Alt を押してツリー範囲に色を付ける", "Alt 키로 트리 영역에 색 지정", "按住 Alt 為樹狀區域著色", "按住 Alt 为树状区域着色" } },
            { "Coloring the folder tree region", new[] { "フォルダーツリー範囲に色を付ける", "폴더 트리 영역에 색 지정", "為資料夾樹狀區域著色", "为文件夹树状区域着色" } },
            { "Remove this swatch from the shared palette? Existing colors will be kept.", new[] { "共有パレットからこの色を削除しますか？適用済みの色は保持されます。", "공유 팔레트에서 이 색상을 제거할까요? 적용된 색상은 유지됩니다.", "要從共用調色盤移除此色塊嗎？已套用的顏色會保留。", "要从共享调色板移除此色块吗？已应用的颜色会保留。" } },
        };

        private static readonly Dictionary<string, GUIContent> Contents = new Dictionary<string, GUIContent>();
        private static readonly Dictionary<string, GUIContent[]> EnumContents = new Dictionary<string, GUIContent[]>();
        private static SettingsLanguage language = SettingsLanguage.Auto;
        private static SettingsLanguage automaticLanguage = SettingsLanguage.English;

        static SettingsLocalization()
        {
            // DockArea can deserialize GUIContent owners before Unity permits native
            // preference and system-language queries. Static lookups stay managed-only.
            EditorApplication.update += InitializeLanguage;
        }

        private static void InitializeLanguage()
        {
            EditorApplication.update -= InitializeLanguage;
            automaticLanguage = AutomaticLanguage();
            // Share changes inside this editor without requiring another Decorator assembly.
            var domain = AppDomain.CurrentDomain;
            var listeners = domain.GetData(LanguageListeners) as Action;
            domain.SetData(LanguageListeners, listeners + ApplyLanguage);
            ApplyLanguage();
        }

        private static void ApplyLanguage()
        {
            language = LoadLanguage();
            // Auto may still be Auto while its resolved language changed from the
            // safe English fallback. Refresh existing GUIContent references as well.
            RefreshContents();
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        }

        private static void RefreshContents()
        {
            foreach (KeyValuePair<string, GUIContent> entry in Contents)
            {
                int separator = entry.Key.IndexOf('\0');
                entry.Value.text = Text(entry.Key.Substring(0, separator));
                entry.Value.tooltip = Text(entry.Key.Substring(separator + 1));
            }
            LanguageChanged?.Invoke();
        }

        internal static event Action LanguageChanged;

        private static SettingsLanguage LoadLanguage()
        {
            int index = Array.IndexOf(LanguageCodes, EditorPrefs.GetString(PreferenceKey, "auto"));
            return index < 0 ? SettingsLanguage.English : (SettingsLanguage)index;
        }

        private static SettingsLanguage AutomaticLanguage()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Japanese:
                    return SettingsLanguage.Japanese;
                case SystemLanguage.Korean:
                    return SettingsLanguage.Korean;
                case SystemLanguage.ChineseTraditional:
                    return SettingsLanguage.TraditionalChinese;
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified:
                    return SettingsLanguage.SimplifiedChinese;
                default:
                    return SettingsLanguage.English;
            }
        }

        internal static SettingsLanguage Language
        {
            get => language;
            set
            {
                if ((int)value < 0 || (int)value >= LanguageCodes.Length || language == value)
                    return;

                EditorPrefs.SetString(PreferenceKey, LanguageCodes[(int)value]);
                (AppDomain.CurrentDomain.GetData(LanguageListeners) as Action)?.Invoke();
            }
        }

        internal static string Text(string source)
        {
            SettingsLanguage resolvedLanguage = language == SettingsLanguage.Auto ? automaticLanguage : language;
            if (string.IsNullOrEmpty(source) || resolvedLanguage == SettingsLanguage.English)
                return source;

            return Translations.TryGetValue(source, out string[] translations) ? translations[(int)resolvedLanguage - (int)SettingsLanguage.Japanese] : source;
        }

        internal static GUIContent Content(string text, string tooltip = null)
        {
            string key = text + "\0" + tooltip;
            if (!Contents.TryGetValue(key, out GUIContent content))
            {
                content = new GUIContent(Text(text), Text(tooltip));
                Contents.Add(key, content);
            }
            return content;
        }

        internal static GUIContent Icon(string icon, string tooltip)
        {
            GUIContent content = Content(string.Empty, tooltip);
            content.image = EditorGUIUtility.IconContent(icon).image;
            return content;
        }

        internal static GUIContent[] EnumLabels(string[] names)
        {
            string key = string.Join("\0", names);
            if (!EnumContents.TryGetValue(key, out GUIContent[] labels))
            {
                labels = new GUIContent[names.Length];
                for (int i = 0; i < names.Length; i++)
                    labels[i] = Content(names[i]);
                EnumContents.Add(key, labels);
            }
            return labels;
        }
    }
}
