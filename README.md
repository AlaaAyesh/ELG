# ELG - Edary License Generator

تطبيق سطح مكتب لإنشاء رخص Edary بسهولة.

## المتطلبات

- **ملف private_key.pem** يجب أن يكون في أحد المواقع التالية:
  - `C:\Users\[اسم المستخدم]\private_key.pem`
  - أو في نفس مجلد البرنامج

## الاستخدام

1. شغّل **ELG.exe**
2. أدخل **اسم العميل**
3. أدخل **تاريخ الانتهاء** بصيغة YYYY-MM-DD (مثال: 2025-12-31)
4. أدخل **Machine ID** من تطبيق الجهاز المستهدف
5. اضغط **إنشاء الرخصة**

سيتم حفظ ملف الرخصة في مجلد `licenses` داخل مجلد البرنامج، ويمكن نسخه إلى `C:\ProgramData\Edary\license.key` على الجهاز المستهدف.

## البناء

```bash
dotnet build
dotnet publish -c Release -o ELG-Output
```

الملف الناتج: `ELG-Output\ELG.exe` (ملف واحد يعمل بدون تثبيت .NET)
