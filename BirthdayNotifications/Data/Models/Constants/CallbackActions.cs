namespace BirthdayNotifications.Data.Models.Constants;

public static class CallbackActions
{
    #region TimeZone
    public const string TimeZonePrefix = "tz_";
    public const string TimeZoneRegionPrefix = "tz_region_";
    public const string TimeZonePagePrefix = "tz_page_";
    public const string TimeZoneCustomInput = "tz_custom";
    #endregion TimeZone

    #region Rule
    public const string AddDefaultRule = "def_rule_add";
    public const string DeleteDefaultRule = "def_rule_del";
    public const string DefaultRulePagePrefix = "def_rule_page_";

    public const string Rule = "rule_menu";
    public const string AddRule = "rule_add";
    public const string DeleteRule = "rule_del";
    public const string RuleToggle = "rule_toggle";
    public const string RulePagePrefix = "rule_page_";
    #endregion Rule

    #region Menu
    public const string MenuAdd = "menu_add";
    public const string MenuCancel = "menu_cancel";
    public const string MenuDefaultRules = "menu_rule_def";
    public const string MenuList = "menu_list";
    public const string MenuSkip = "menu_skip";
    public const string MenuStart = "menu_start";
    public const string MenuTimeZone = "menu_tz";
    public const string Ignore = "ignore";
    #endregion Menu

    #region Person
    public const string Delete = "person_delete";
    public const string Edit = "person_edit";
    public const string EditDate = "person_edit_date";
    public const string EditDesc = "person_edit_desc";
    public const string EditName = "person_edit_name";
    public const string PagePrefix = "person_page_";
    #endregion Person
}
