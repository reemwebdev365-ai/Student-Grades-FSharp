# Demo Script (المناقشة 17/12/2026)

## قبل العرض
- dotnet build و dotnet test على main.
- احذفي students.json القديم عشان تبدأي من sampleStudents.

## الخطوات
1. شغّلي البرنامج: dotnet run --project StudentGrades
2. Login بـ viewer / viewer123. وريهم إن أزرار Add/Edit/Delete متعطلة.
3. افتحي Reports من الـ Viewer (القراءة مسموحة).
4. اقفلي وادخلي بـ admin / admin123.
5. Add: أضيفي طالب جديد. جرّبي Id مكرر واسم فاضي ودرجة 101 لإظهار رسايل Validation.
6. Edit: عدّلي درجة طالب وشوفي المتوسط والـ Letter اتغيروا.
7. Delete: احذفي طالب (تأكيد YesNo).
8. Search: اكتبي جزء من اسم (case-insensitive).
9. Reports: وريهم الملخص، جدول المواد، الترتيب، ورسم A..F.
10. اقفلي البرنامج وافتحيه: البيانات لسه موجودة (Storage).
11. dotnet test Tests: وريهم الاختبارات.
12. Git: Insights ثم Contributors (الـ 7 ظاهرين).

## لو سألوا
- ليه Record؟ ليه Result؟ فين Pattern Matching؟ فين mutable؟ (القسم 10 في الخطة)