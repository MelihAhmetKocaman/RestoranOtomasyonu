using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;

namespace RestoranOtomasyonu.WinUI.Yardimcilar;

/// <summary>
/// DevExpress bileşenlerinin kendi metinlerini (mesaj kutusu düğmeleri, grid menüleri, arama paneli,
/// tarih seçici...) Türkçeye çevirir. DevExpress bu iş için Localizer sınıflarını sunar; alt sınıf
/// GetLocalizedString metodunu ezer (override), çevirisi olmayan metinler için temel sınıfın İngilizce
/// metni kullanılır.
/// </summary>
internal static class TurkceYerellestirme
{
    /// <summary>Türkçe yerelleştiricileri etkinleştirir. Program açılırken, ilk form oluşmadan çağrılır.</summary>
    public static void Uygula()
    {
        Localizer.Active = new EditorYerellestirici();
        GridLocalizer.Active = new GridYerellestirici();
    }

    /// <summary>Editörler ve XtraMessageBox için Türkçe metinler.</summary>
    private sealed class EditorYerellestirici : Localizer
    {
        private static readonly Dictionary<StringId, string> Metinler = new()
        {
            [StringId.XtraMessageBoxOkButtonText] = "Tamam",
            [StringId.XtraMessageBoxCancelButtonText] = "Vazgeç",
            [StringId.XtraMessageBoxYesButtonText] = "Evet",
            [StringId.XtraMessageBoxNoButtonText] = "Hayır",
            [StringId.XtraMessageBoxAbortButtonText] = "Durdur",
            [StringId.XtraMessageBoxRetryButtonText] = "Yeniden dene",
            [StringId.XtraMessageBoxIgnoreButtonText] = "Yoksay",
            [StringId.XtraMessageBoxDoNotShowThisMessageAgain] = "Bu mesajı bir daha gösterme",
            [StringId.OK] = "Tamam",
            [StringId.Cancel] = "Vazgeç",
            [StringId.Apply] = "Uygula",
            [StringId.DateEditToday] = "Bugün",
            [StringId.DateEditClear] = "Temizle",
            [StringId.CaptionError] = "Hata",
            [StringId.InvalidValueText] = "Geçersiz değer",
            [StringId.SearchControlNullValuePrompt] = "Ara...",
            [StringId.LookUpEditValueIsNull] = "[Seçilmedi]",
            [StringId.CheckChecked] = "İşaretli",
            [StringId.CheckUnchecked] = "İşaretsiz",
            [StringId.TextEditMenuUndo] = "Geri al",
            [StringId.TextEditMenuCut] = "Kes",
            [StringId.TextEditMenuCopy] = "Kopyala",
            [StringId.TextEditMenuPaste] = "Yapıştır",
            [StringId.TextEditMenuDelete] = "Sil",
            [StringId.TextEditMenuSelectAll] = "Tümünü seç",
            [StringId.FilterShowAll] = "(Tümü)",
            [StringId.FilterEmptyEnter] = "<değer girin>",
            [StringId.FilterEmptyValue] = "(Boş)",
            [StringId.FilterClauseContains] = "İçerir",
            [StringId.FilterClauseDoesNotContain] = "İçermez",
            [StringId.FilterClauseBeginsWith] = "İle başlar",
            [StringId.FilterClauseEndsWith] = "İle biter",
            [StringId.FilterClauseEquals] = "Eşittir",
            [StringId.FilterClauseDoesNotEqual] = "Eşit değildir",
            [StringId.FilterClauseGreater] = "Büyüktür",
            [StringId.FilterClauseGreaterOrEqual] = "Büyük veya eşittir",
            [StringId.FilterClauseLess] = "Küçüktür",
            [StringId.FilterClauseLessOrEqual] = "Küçük veya eşittir",
            [StringId.FilterClauseBetween] = "Arasında",
            [StringId.FilterClauseIsNull] = "Boş",
            [StringId.FilterClauseIsNotNull] = "Boş değil",
            [StringId.FilterGroupAnd] = "Ve",
            [StringId.FilterGroupOr] = "Veya",
            [StringId.FilterMenuConditionAdd] = "Koşul ekle",
            [StringId.FilterMenuGroupAdd] = "Grup ekle",
            [StringId.FilterMenuClearAll] = "Tümünü temizle",
            [StringId.FilterMenuRowRemove] = "Satırı kaldır",
            [StringId.FilterPopupToolbarIncrementalSearch] = "Yazdıkça ara",
            [StringId.FilterPopupToolbarInvertFilter] = "Seçimi tersine çevir",
            [StringId.ProgressExport] = "Dışa aktarılıyor",
            [StringId.ProgressPrinting] = "Yazdırılıyor",
            [StringId.ProgressCreateDocument] = "Belge oluşturuluyor",
            [StringId.ProgressCancel] = "Vazgeç",
            [StringId.ProgressLoadingData] = "Veriler yükleniyor",
            [StringId.ProgressPanelDefaultCaption] = "Lütfen bekleyin",
            [StringId.ProgressPanelDefaultDescription] = "Yükleniyor...",
            [StringId.NoneItemText] = "(Yok)",
        };

        /// <inheritdoc />
        public override string GetLocalizedString(StringId id) =>
            Metinler.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
    }

    /// <summary>GridControl menüleri, arama paneli ve filtre pencereleri için Türkçe metinler.</summary>
    private sealed class GridYerellestirici : GridLocalizer
    {
        private static readonly Dictionary<GridStringId, string> Metinler = new()
        {
            [GridStringId.FindControlFindButton] = "Bul",
            [GridStringId.FindControlClearButton] = "Temizle",
            [GridStringId.FindControlNextButton] = "Sonraki",
            [GridStringId.FindControlPrevButton] = "Önceki",
            [GridStringId.FindNullPrompt] = "Aranacak metni yazın...",
            [GridStringId.NoSearchResults] = "Sonuç bulunamadı",
            [GridStringId.GridGroupPanelText] = "Gruplamak için bir sütun başlığını buraya sürükleyin",
            [GridStringId.GridNewRowText] = "Yeni satır eklemek için tıklayın",
            [GridStringId.CustomizationCaption] = "Sütunları özelleştir",
            [GridStringId.CustomizationColumns] = "Sütunlar",
            [GridStringId.CustomizationFormColumnHint] = "Gizlemek için sütun başlığını buraya sürükleyin",
            [GridStringId.FilterPanelCustomizeButton] = "Filtreyi düzenle",
            [GridStringId.PopupFilterAll] = "(Tümü)",
            [GridStringId.PopupFilterCustom] = "(Özel)",
            [GridStringId.PopupFilterBlanks] = "(Boşlar)",
            [GridStringId.PopupFilterNonBlanks] = "(Boş olmayanlar)",
            [GridStringId.FilterBuilderCaption] = "Filtre düzenleyici",
            [GridStringId.FilterBuilderOkButton] = "Tamam",
            [GridStringId.FilterBuilderCancelButton] = "Vazgeç",
            [GridStringId.FilterBuilderApplyButton] = "Uygula",
            [GridStringId.CustomFilterDialogFormCaption] = "Özel filtre",
            [GridStringId.CustomFilterDialogCaption] = "Şu koşula uyan satırları göster:",
            [GridStringId.CustomFilterDialogRadioAnd] = "Ve",
            [GridStringId.CustomFilterDialogRadioOr] = "Veya",
            [GridStringId.CustomFilterDialogOkButton] = "Tamam",
            [GridStringId.CustomFilterDialogCancelButton] = "Vazgeç",
            [GridStringId.CustomFilterDialogClearFilter] = "Filtreyi temizle",
            [GridStringId.WindowErrorCaption] = "Hata",
            [GridStringId.WindowWarningCaption] = "Uyarı",
            [GridStringId.ColumnViewExceptionMessage] = " Değeri düzeltmek ister misiniz?",
            [GridStringId.MenuColumnSortAscending] = "Artan sırala",
            [GridStringId.MenuColumnSortDescending] = "Azalan sırala",
            [GridStringId.MenuColumnClearSorting] = "Sıralamayı kaldır",
            [GridStringId.MenuColumnClearAllSorting] = "Tüm sıralamaları kaldır",
            [GridStringId.MenuColumnGroup] = "Bu sütuna göre grupla",
            [GridStringId.MenuColumnUnGroup] = "Gruplamayı kaldır",
            [GridStringId.MenuColumnGroupBox] = "Gruplama alanını göster",
            [GridStringId.MenuColumnShowColumn] = "Sütunu göster",
            [GridStringId.MenuColumnRemoveColumn] = "Sütunu gizle",
            [GridStringId.MenuColumnColumnCustomization] = "Sütun seçici",
            [GridStringId.MenuColumnBestFit] = "En uygun genişlik",
            [GridStringId.MenuColumnBestFitAllColumns] = "En uygun genişlik (tüm sütunlar)",
            [GridStringId.MenuColumnFilterEditor] = "Filtre düzenleyici...",
            [GridStringId.MenuColumnClearFilter] = "Filtreyi temizle",
            [GridStringId.MenuColumnFindFilterShow] = "Arama panelini göster",
            [GridStringId.MenuColumnFindFilterHide] = "Arama panelini gizle",
            [GridStringId.MenuColumnAutoFilterRowShow] = "Filtre satırını göster",
            [GridStringId.MenuColumnAutoFilterRowHide] = "Filtre satırını gizle",
            [GridStringId.MenuColumnConditionalFormatting] = "Koşullu biçimlendirme",
            [GridStringId.MenuColumnExpressionEditor] = "İfade düzenleyici...",
            [GridStringId.MenuGroupPanelShow] = "Gruplama alanını göster",
            [GridStringId.MenuGroupPanelHide] = "Gruplama alanını gizle",
            [GridStringId.MenuGroupPanelFullExpand] = "Tümünü genişlet",
            [GridStringId.MenuGroupPanelFullCollapse] = "Tümünü daralt",
            [GridStringId.MenuGroupPanelClearGrouping] = "Gruplamayı temizle",
            [GridStringId.MenuGroupRowExpand] = "Genişlet",
            [GridStringId.MenuGroupRowCollapse] = "Daralt",
            [GridStringId.MenuFooterSum] = "Toplam",
            [GridStringId.MenuFooterMin] = "En küçük",
            [GridStringId.MenuFooterMax] = "En büyük",
            [GridStringId.MenuFooterCount] = "Sayı",
            [GridStringId.MenuFooterAverage] = "Ortalama",
            [GridStringId.MenuFooterNone] = "Yok",
            [GridStringId.MenuFooterAddSummaryItem] = "Yeni özet ekle",
            [GridStringId.MenuFooterClearSummaryItems] = "Özetleri temizle",
            [GridStringId.CheckboxSelectorColumnCaption] = "Seç",
            [GridStringId.EditFormUpdateButton] = "Kaydet",
            [GridStringId.EditFormCancelButton] = "Vazgeç",
        };

        /// <inheritdoc />
        public override string GetLocalizedString(GridStringId id) =>
            Metinler.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
    }
}
