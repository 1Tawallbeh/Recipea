namespace Recipea.Helpers;

public class Lang
{
    private readonly IHttpContextAccessor _accessor;

    public Lang(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    public bool IsArabic => _accessor.HttpContext?.Request.Cookies["lang"] == "ar";

    public string T(string key)
    {
        if (IsArabic && Arabic.TryGetValue(key, out var value))
            return value;
        return key;
    }

    private static readonly Dictionary<string, string> Arabic = new()
    {
        ["MAIN MENU"] = "القائمة الرئيسية",
        ["TOOLS"] = "الأدوات",
        ["OTHER"] = "أخرى",
        ["All Recipes"] = "كل الوصفات",
        ["Favorites"] = "المفضلة",
        ["New Recipe"] = "وصفة جديدة",
        ["+ New Recipe"] = "+ وصفة جديدة",
        ["Shopping List"] = "قائمة التسوق",
        ["Calculator"] = "الحاسبة",
        ["Meal Planner"] = "مخطط الوجبات",
        ["Help"] = "المساعدة",
        ["Welcome"] = "أهلاً",

        ["Welcome to"] = "أهلاً بك في",
        ["Organize and save your food recipes in one place."] = "نظّم واحفظ وصفاتك في مكان واحد.",
        ["Browse Recipes"] = "تصفح الوصفات",

        ["Search by name or ingredient"] = "ابحث بالاسم أو المكوّن",
        ["All Categories"] = "كل التصنيفات",
        ["Search"] = "بحث",
        ["No recipes found."] = "لا توجد وصفات.",
        ["No favorite recipes yet."] = "لا توجد وصفات مفضلة بعد.",
        ["No Image"] = "لا توجد صورة",
        ["min"] = "دقيقة",
        ["kcal"] = "سعرة",
        ["servings"] = "حصص",

        ["Breakfast"] = "فطور",
        ["Lunch"] = "غداء",
        ["Dinner"] = "عشاء",
        ["Desserts"] = "حلويات",
        ["Baking"] = "مخبوزات",
        ["Salad"] = "سلطات",
        ["Other"] = "أخرى",

        ["Back to Recipes"] = "رجوع للوصفات",
        ["Add to Favorites"] = "أضف للمفضلة",
        ["Remove Favorite"] = "إزالة من المفضلة",
        ["Edit"] = "تعديل",
        ["Delete"] = "حذف",
        ["Delete this recipe?"] = "هل تريد حذف الوصفة؟",
        ["Ingredients"] = "المكونات",
        ["Instructions"] = "الخطوات",
        ["Add to Shopping List"] = "أضف لقائمة التسوق",

        ["Add New Recipe"] = "إضافة وصفة",
        ["Edit Recipe"] = "تعديل الوصفة",
        ["Name"] = "الاسم",
        ["Category"] = "التصنيف",
        ["-- Choose --"] = "-- اختر --",
        ["Calories"] = "السعرات",
        ["Rating (1-5)"] = "التقييم (1-5)",
        ["Servings"] = "عدد الحصص",
        ["Time (minutes)"] = "الوقت (دقائق)",
        ["Image URL"] = "رابط الصورة",
        ["Ingredients (one per line)"] = "المكونات (كل مكوّن بسطر)",
        ["Instructions (one step per line)"] = "الخطوات (كل خطوة بسطر)",
        ["Submit"] = "إرسال",
        ["Save"] = "حفظ",
        ["Cancel"] = "إلغاء",

        ["Item name"] = "اسم الغرض",
        ["Add"] = "إضافة",
        ["Your shopping list is empty."] = "قائمة التسوق فارغة.",
        ["Item"] = "الغرض",
        ["Label"] = "التصنيف",
        ["Status"] = "الحالة",
        ["Bought"] = "تم الشراء",
        ["Mark as bought"] = "تحديد كمشترى",
        ["Remove"] = "حذف",
        ["Shopping"] = "تسوق",
        ["Healthy"] = "صحي",
        ["Vegetables"] = "خضار",
        ["Meat"] = "لحوم",

        ["Calories Calculator"] = "حاسبة السعرات",
        ["Calories (per 100 g)"] = "السعرات (لكل 100 غرام)",
        ["Amount (g)"] = "الكمية (غرام)",
        ["Total calories"] = "مجموع السعرات",
        ["Calories per serving"] = "السعرات لكل حصة",

        ["Chocolate Lava Cake"] = "كيكة الشوكولاتة الذائبة",
        ["Greek Salad"] = "سلطة يونانية",
        ["Margherita Pizza"] = "بيتزا مارغريتا",
        ["Banana Pancakes"] = "بان كيك الموز",

        ["Mon"] = "الإثنين",
        ["Tue"] = "الثلاثاء",
        ["Wed"] = "الأربعاء",
        ["Thu"] = "الخميس",
        ["Fri"] = "الجمعة",
        ["Sat"] = "السبت",
        ["Sun"] = "الأحد",

        ["All Recipes: browse, search and filter recipes."] = "كل الوصفات: تصفح الوصفات وابحث عنها وصنّفها.",
        ["New Recipe: write each ingredient and step on a new line."] = "وصفة جديدة: اكتب كل مكوّن وكل خطوة بسطر جديد.",
        ["Favorites: recipes you saved."] = "المفضلة: الوصفات التي حفظتها.",
        ["Shopping List: items you need to buy."] = "قائمة التسوق: الأغراض التي تحتاج شراءها.",
        ["Calculator: calories per amount and per serving."] = "الحاسبة: السعرات حسب الكمية ولكل حصة.",
        ["Meal Planner: choose a recipe for each meal."] = "مخطط الوجبات: اختر وصفة لكل وجبة."
    };
}
