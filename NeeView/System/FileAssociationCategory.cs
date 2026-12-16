namespace NeeView
{
    public enum FileAssociationCategory
    {
        [AliasName("Word.ForNeeView")]
        ForNeeView,

        [AliasName("Word.Image")]
        Image,

        [AliasName("Word.Archive")]
        Archive,

        [AliasName("Word.Media")]
        Media,
    }

    public static class FileAssociationCategoryExtensions
    {
        public static string ToIconPath(this FileAssociationCategory category)
        {
            // 물뷰 아이콘(물방울)은 실행 파일에 들어 있다. 우클릭 메뉴와 같은 아이콘을 쓴다.
            return Environment.AssemblyLocation;
        }
    }
}