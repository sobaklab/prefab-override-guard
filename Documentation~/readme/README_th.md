<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · [繁體中文](README_zh-TW.md) · [日本語](README_ja.md) · [한국어](README_ko.md) · [Türkçe](README_tr.md) · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · **ไทย** · [Deutsch](README_de.md) · [Español](README_es.md) · [Français](README_fr.md) · [Українська](README_uk.md) · [Polski](README_pl.md) · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · [Italiano](README_it.md) · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="ไอคอน Prefab Override Guard">

# Prefab Override Guard

### หยุดไม่ให้ Unity สร้าง override ให้ prefab instance ของคุณทันทีที่วางลงไป

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[เริ่มต้นอย่างรวดเร็ว](#quick-start) · [คุณสมบัติ](#features) · [การตั้งค่า](#settings) · [การล้างข้อมูล](#cleanup) · [คำถามที่พบบ่อย](#faq)

</div>

---

เมื่อคุณวาง prefab ลงใน scene หรือใน prefab อื่น Unity จะบันทึกตำแหน่ง การหมุน และชื่อของ root instance เป็น **override** โดยไม่แจ้งให้ทราบ หลังจากนั้นการแก้ไข prefab จะไม่ย้ายหรือเปลี่ยนชื่อ instance นั้นอีกต่อไป คุณต้องหามันให้เจอแล้วกด **Revert** ด้วยมือ และ instance ใดที่พลาดไปก็จะกลายเป็นบั๊ก

Prefab Override Guard จะลบ override อัตโนมัติเหล่านั้นทันทีที่วาง instance ลงไป ทำให้ instance ยังคงตาม prefab ของมันอยู่ หากคุณต้องการให้ instance ใดต่างออกไปจริง ๆ ให้แก้ไขเอง แล้ว override นั้นจะถูกเก็บไว้ นอกจากนี้ยังมีการล้างด้วยคลิกเดียวสำหรับ override ส่วนเกินที่มีอยู่ในโปรเจกต์ของคุณแล้ว

## ก่อน / หลัง

<table>
  <tr>
    <th>ก่อน: ค่าเริ่มต้นของ Unity</th>
    <th>หลัง: เมื่อใช้ Prefab Override Guard</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="ก่อน: instance ที่วางลงไปได้รับ override ของ Position"></td>
    <td><img src="../assets/after.gif" width="288" alt="หลัง: instance ที่วางลงไปคงค่าของ prefab ไว้"></td>
  </tr>
</table>

<a id="quick-start"></a>

## เริ่มต้นอย่างรวดเร็ว

1. ใน Unity ให้เปิด **Window > Package Manager** คลิก **+** แล้วเลือก **Add package from git URL...**
2. วาง URL แล้วคลิก **Add**:

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. เสร็จแล้ว: ระบบป้องกันเปิดอยู่โดยค่าเริ่มต้น ลาก prefab ลงใน scene หรือใน prefab แล้ว Transform ของ root จะไม่มี override
4. ทางเลือก: เปิด **Tools > Prefab Override Guard > Settings** เพื่อเปลี่ยนสิ่งที่ระบบจัดการ และรัน **Clean Up Redundant Overrides** สักครั้งเพื่อจัดระเบียบโปรเจกต์ที่มีอยู่

ต้องใช้ Unity 2022.3 ขึ้นไป ทำงานเฉพาะใน Editor ไม่มีสิ่งใดถูกเพิ่มลงในบิลด์ของคุณ

<a id="features"></a>

## คุณสมบัติ

- **ระบบป้องกันขณะวาง** เมื่อวาง prefab instance Unity จะบันทึก Transform/RectTransform ของ root และชื่อ root ของมัน ระบบป้องกันจะ revert สิ่งเหล่านี้ทันที พร้อมกับ override อื่น ๆ บน instance ที่เพิ่งวางซึ่งมีค่าเท่ากับ prefab การกระทำที่จัดการ:
  - **Drag from Project window** (เปิดโดยค่าเริ่มต้น): override ของ Transform ที่ root ทั้งหมดจะถูก revert รวมถึงการวางลงใน Scene view ด้วย instance จะถูกวางที่ตำแหน่งของ prefab ไม่ใช่ตำแหน่งของเมาส์
  - **Instantiated by script** (เปิดโดยค่าเริ่มต้น): revert เฉพาะ override ที่เท่ากับ prefab ดังนั้นค่าที่สคริปต์ตั้งใจกำหนดไว้จะถูกเก็บไว้
  - **Duplicate / Paste** (ปิดโดยค่าเริ่มต้น): revert เฉพาะ override ที่เท่ากับ prefab ส่วน override ที่ตั้งใจทำไว้บนสำเนาจะถูกเก็บไว้
  - **Reparent** (ปิดโดยค่าเริ่มต้น): override ของ Transform ที่ root ทั้งหมดจะถูก revert เมื่อ instance ถูกย้ายไปอยู่ใต้ parent ใหม่ การจัดลำดับใหม่ภายใต้ parent เดิมไม่ถือเป็น reparent
- **Don't number names** (ปิดโดยค่าเริ่มต้น) Unity จะเพิ่มตัวเลขเช่น "(1)" เมื่อคุณวาง prefab ไว้ข้าง object ที่ชื่อเหมือนกัน และเมื่อคุณ duplicate หรือ paste เมื่อเปิดตัวเลือกนี้ instance ที่วางจะคงชื่อของ prefab ไว้ และสำเนาจะคงชื่อของ object ต้นฉบับไว้ โดยไม่มี override ของชื่อเมื่อชื่อนั้นเท่ากับชื่อของ prefab
- **Undo เพียงขั้นตอนเดียว** การ revert เป็นส่วนหนึ่งของขั้นตอน Undo ของการวาง ดังนั้น Ctrl+Z ครั้งเดียวจึงย้อนทั้งสองอย่าง ส่วน Undo และ Redo เองจะไม่ทริกเกอร์ระบบป้องกัน
- **Scene และ Prefab Mode** ใช้ได้ทั้งสองแบบ ในทุกระดับความลึกของการซ้อน
- **การล้างข้อมูล** คำสั่งเดียวลบ override ส่วนเกิน (ค่าที่เท่ากับ prefab) จากทุก scene และ prefab ภายใต้ `Assets/` โดยมีการนับแบบ dry-run และการยืนยันก่อน
- **เหมาะกับการทำงานเป็นทีม** การตั้งค่าอยู่ในไฟล์ JSON ไฟล์เดียวภายใต้ `ProjectSettings/` ที่คุณ commit ได้
- **UI หลายภาษา** หน้าต่างการตั้งค่ามีให้เลือกเป็นภาษาอังกฤษ ญี่ปุ่น เกาหลี จีนตัวย่อ และจีนตัวเต็ม และตามภาษาของ Editor โดยค่าเริ่มต้น

<a id="how-it-works"></a>

## หลักการทำงาน

- ระบบป้องกันรับฟัง `ObjectChangeEvents` ของ Unity สำหรับ object ที่ถูกสร้างและถูกย้าย parent รวมถึงการลากและวางบน Hierarchy และ Scene view เพื่อดูว่า instance ถูกวางด้วยวิธีใด
- จากนั้นจะแก้ไขรายการการเปลี่ยนแปลงพร็อพเพอร์ตีของ instance ด้วย `PrefabUtility.SetPropertyModifications` โดยลบเรคคอร์ดที่ Unity เพิ่มเข้ามา ไม่มีสิ่งที่คุณมองเห็นเปลี่ยนไป ยกเว้นค่าที่การกระทำนั้นมีจุดประสงค์จะ revert
- Duplicate / Paste ถูกจดจำจากชื่อกลุ่ม Undo ของ Unity รองรับ Editor ที่แปลเป็นภาษาอื่นโดยอ่านชื่อที่แปลแล้วจากไฟล์ `.po` ของ Editor เอง
- พร็อพเพอร์ตีของ Transform ที่ root ซึ่งถูก revert ไม่ว่าค่าจะเป็นอย่างไร (Drag, Reparent): `m_LocalPosition`, `m_LocalRotation`, `m_LocalEulerAnglesHint`, `m_LocalScale` รวมถึง `m_AnchoredPosition`, `m_SizeDelta`, `m_AnchorMin`, `m_AnchorMax` และ `m_Pivot` บน RectTransform พร็อพเพอร์ตีอื่นทั้งหมดจะถูก revert ก็ต่อเมื่อค่าเท่ากับ prefab
- nested prefab instance ภายใน prefab ที่วางลงไปจะไม่ถูกแตะต้อง override ของมันเป็นของ asset prefab นั้น

<a id="settings"></a>

## การตั้งค่า

เปิด **Tools > Prefab Override Guard > Settings** การเปลี่ยนแปลงจะถูกบันทึกทันที

| การตั้งค่า | ค่าเริ่มต้น | คำอธิบาย |
|---------|---------|-------------|
| Enabled | On | เปิดหรือปิดระบบป้องกันขณะวาง เมื่อปิดจะไม่มีอะไรถูกจัดการ |
| Drag from Project window | On | revert override ของ Transform ที่ root ทั้งหมดบน instance ที่ลากจากหน้าต่าง Project ไปยัง Hierarchy หรือ Scene view |
| Instantiated by script | On | revert override ที่เท่ากับ prefab บน instance ที่สคริปต์สร้างขึ้น ตรวจพบเฉพาะการสร้างที่ลงทะเบียนด้วย `Undo.RegisterCreatedObjectUndo` (เพื่อให้ Ctrl+Z ลบได้) |
| Duplicate / Paste | Off | revert override ที่เท่ากับ prefab บน instance ที่สร้างด้วย Duplicate (Ctrl+D) หรือ Copy และ Paste |
| Don't number names | Off | instance ที่ลากมาคงชื่อของ prefab และสำเนาจาก Duplicate / Paste คงชื่อของ object ต้นฉบับ โดยไม่มีตัวเลขเช่น "(1)" object ที่ชื่อเดียวกันภายใต้ parent เดียวกันจะแยกแยะยากขึ้น และ `Transform.Find` จะคืนค่าเฉพาะตัวแรก |
| Reparent | Off | revert override ของ Transform ที่ root ทั้งหมดเมื่อ instance ถูกย้ายไปอยู่ใต้ parent ใหม่ instance จะดีดไปที่ค่า local ของ prefab ทำให้ตำแหน่งใน world เปลี่ยน และ override ที่ตั้งใจทำไว้จะสูญหาย |
| Treat tiny float differences as equal | On | เมื่อเปรียบเทียบกับ prefab ค่าที่ต่างกันไม่เกินค่า tolerance จะถือว่าเท่ากัน |
| Tolerance | 0.0001 | ความต่างสูงสุดที่ถือว่าเท่ากัน ตั้งได้ตั้งแต่ 0 ถึง 0.01 |

การตั้งค่าถูกเก็บไว้ใน `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json` **ให้ commit ไฟล์นี้** เพื่อแชร์การตั้งค่ากับทีมของคุณ ใช้ได้ทั้งสองทาง: หากคนหนึ่งปิดระบบป้องกันแล้ว commit ไฟล์ ระบบจะปิดสำหรับทุกคน การเปลี่ยนแปลงของไฟล์บนดิสก์ (เช่นหลัง pull) จะถูกรับรู้อัตโนมัติ หากไฟล์เป็นแบบอ่านอย่างเดียวหรือถูกล็อก Unity จะพยายาม check out ถ้าไม่สำเร็จ จะมีคำเตือนถูกเขียนลง Console และการเปลี่ยนแปลงจะไม่ถูกบันทึก

เมนู **Language** ที่ด้านบนของหน้าต่างเป็นค่ากำหนดส่วนตัวที่เก็บใน `EditorPrefs` ไม่แชร์กับทีม **Auto (Editor)** ตามภาษาของ Unity Editor และถอยกลับไปใช้ภาษาอังกฤษหากไม่มี ข้อความใน Console เป็นภาษาอังกฤษเสมอ

<a id="cleanup"></a>

## การล้างข้อมูล

คลิก **Clean Up Redundant Overrides** ในหน้าต่างการตั้งค่า

1. ไม่ทำงานใน Play Mode scene และ prefab ที่ยังไม่ได้บันทึกต้องบันทึกก่อน หากยังมีสิ่งใดที่ยังไม่ได้บันทึก การล้างจะหยุดและแจ้งให้คุณทราบ
2. ทุก prefab และ scene ภายใต้ `Assets/` จะถูกสแกนโดยไม่เปลี่ยนแปลงสิ่งใด และนับ override ส่วนเกิน คุณสามารถยกเลิกการสแกนได้
3. กล่องโต้ตอบยืนยันจะแสดงจำนวน override และไฟล์ที่จะเปลี่ยน ค่า tolerance ที่ใช้ และจำนวนไฟล์ที่แก้ไขไม่ได้ scene ที่ปิดอยู่ไม่สามารถ undo ได้ ดังนั้นให้ commit งานของคุณก่อน
4. หลังจากคุณยืนยัน ไฟล์ที่แก้ไขไม่ได้จะถูก check out หากเป็นไปได้ ไฟล์ที่ยังคงเป็นแบบอ่านอย่างเดียวจะถูกข้ามและไม่ถูกเขียนเด็ดขาด ไฟล์อื่นจะถูกล้างและบันทึก พร้อมแถบความคืบหน้าที่คุณยกเลิกได้
5. scene ที่คุณเปิดอยู่จะถูกกู้คืน และสรุปผลจะถูกเขียนลง Console

**ที่ถูก revert:** override บน object และ component ใด ๆ ของ prefab instance (ใน scene และ asset prefab ในทุกระดับความลึกของการซ้อน รวมถึง root ของ Prefab Variant) ที่ค่าเท่ากับ prefab ต้นทาง หรือต่างกันไม่เกินค่า tolerance rotation hint `m_LocalEulerAnglesHint` จะถูก revert พร้อมกับการหมุนของ object เดียวกัน

**ที่ไม่ถูก revert:** override ที่ค่าต่างจาก prefab เรคคอร์ดของพร็อพเพอร์ตีที่ prefab ไม่มีแล้ว ข้อมูล `[SerializeReference]` component และ GameObject ที่ถูกเพิ่มหรือลบ asset ภายใต้ `Packages/` ไฟล์ที่ check out ไม่ได้

<a id="faq"></a>

## คำถามที่พบบ่อย

<details>
<summary><b>ทำไม Unity ถึงสร้าง override เหล่านี้ขึ้นมา?</b></summary>

Unity ถือว่าตำแหน่ง การหมุน และชื่อของ root ของทุก prefab instance เป็น "default override": มันถูกเก็บไว้บน instance เสมอ แม้เมื่อเท่ากับ prefab และถูกซ่อนจากเมนู Overrides นี่คือเหตุผลที่การเปลี่ยน prefab ภายหลังจึงไม่ย้ายหรือเปลี่ยนชื่อ instance ที่วางไว้ก่อนหน้า
</details>

<details>
<summary><b>มันจะลบ override ที่ฉันตั้งใจทำไว้หรือไม่?</b></summary>

ไม่ลบตอนวาง ยกเว้นแหล่งที่เลือกเปิดเองอย่าง **Reparent** ซึ่ง revert override ของ Transform ที่ root ทั้งหมด override ที่คุณทำหลังจากวาง instance แล้วจะถูกเก็บไว้ การล้างข้อมูลจะลบเฉพาะ override ที่ค่าเท่ากับ prefab เท่านั้น override ที่คุณตั้งใจกำหนดให้เท่ากับค่าของ prefab แยกไม่ออกจากอันที่เกิดโดยไม่ตั้งใจ จึงถูกลบด้วย
</details>

<details>
<summary><b>ทำไม instance ภายใน prefab ถึงยังมีเรคคอร์ดหนึ่งรายการ?</b></summary>

ภายใน asset prefab Unity จะเขียน default override ทั้งหมดของ nested instance (หรือ root ของ variant) ที่ถูกบันทึกโดยไม่มี override เลยใหม่ เพื่อป้องกันเรื่องนี้ จึงเก็บเรคคอร์ดหนึ่งรายการไว้: องค์ประกอบ x ของ rotation hint ของ root (`m_LocalEulerAnglesHint.x`) ซึ่งตั้งเป็นค่าของ prefab เอง มันเป็นค่าสำหรับแสดงผลใน Editor เท่านั้น ถูกซ่อนจากเมนู Overrides และไม่มีอะไรแสดงเป็นตัวหนา การหมุนยังคงตาม prefab ใน scene จะไม่มีการเก็บเรคคอร์ดไว้
</details>

<details>
<summary><b>ใช้ได้กับ instance ที่เครื่องมือ Editor ของฉันสร้างหรือไม่?</b></summary>

ได้ หากเครื่องมือนั้นลงทะเบียน object ใหม่ด้วย `Undo.RegisterCreatedObjectUndo` ซึ่งเครื่องมือส่วนใหญ่ทำอยู่แล้วเพื่อให้ Ctrl+Z ใช้งานได้ object ที่สร้างโดยไม่ลงทะเบียน Undo จะไม่ถูก Unity รายงาน ระบบป้องกันจึงมองไม่เห็น
</details>

<details>
<summary><b>มีผลต่อบิลด์หรือ Play Mode ของฉันหรือไม่?</b></summary>

ไม่มี ทุกอย่างอยู่ใน assembly ที่ใช้เฉพาะ Editor ไม่มีสิ่งใดถูกเพิ่มลงในบิลด์ และการล้างข้อมูลปฏิเสธที่จะทำงานใน Play Mode
</details>

<details>
<summary><b>จะแชร์หรือปิดระบบป้องกันสำหรับทีมของฉันได้อย่างไร?</b></summary>

Commit `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json` ทุกคนที่ pull ไปจะได้การตั้งค่าเดียวกัน รวมถึง **Enabled**
</details>

## ข้อจำกัด

- instance ที่สร้างด้วยสคริปต์จะถูกตรวจพบก็ต่อเมื่อลงทะเบียนด้วย `Undo.RegisterCreatedObjectUndo`
- Duplicate / Paste ตรวจพบจากชื่อกลุ่ม Undo ของ Unity หาก Unity เวอร์ชันใดเปลี่ยนชื่อเหล่านั้น สำเนาจะถูกจัดการเหมือน instance ที่สคริปต์สร้าง และเครื่องมือที่กลุ่ม Undo ตั้งชื่อคล้าย "Paste ..." จะถูกจัดการเป็น Duplicate / Paste
- หากสคริปต์เรียก `Undo.IncrementCurrentGroup` ระหว่าง `Undo.RegisterCreatedObjectUndo` กับจบเฟรม การวางและการ revert จะกลายเป็นขั้นตอน Undo แยกกัน
- prefab instance ที่วางภายใต้ parent ที่เพิ่งสร้างใหม่ซึ่งตัวมันเองไม่ใช่ prefab instance (เช่นสคริปต์ที่สร้าง GameObject ว่างและเติมข้อมูลในขั้นตอนเดียว) จะไม่ถูกประมวลผล
- ภายใน asset prefab instance ที่ปกติจะไม่มี override เลยจะเก็บเรคคอร์ด rotation hint ไว้หนึ่งรายการ (ดูคำถามที่พบบ่อย) หากการหมุนของ prefab เปลี่ยนในภายหลัง Inspector อาจแสดงการหมุนเดิมด้วยมุมที่ต่างกันแต่เทียบเท่ากัน
- Don't number names หาต้นฉบับของสำเนาด้วย prefab และด้วยชื่อที่ไม่มีตัวเลขของ Unity: ก่อนอื่นคือก่อนสำเนาทันที (ตำแหน่งที่ Duplicate วางไว้) จากนั้นในการเลือกล่าสุด แล้วจึงในกลุ่ม sibling ของสำเนา หากไม่พบ สำเนาจะได้ชื่อโดยไม่มีตัวเลข
- การล้างข้อมูลจะบันทึก prefab และ scene ที่เปลี่ยนแปลงแต่ละรายการซ้ำทั้งไฟล์ ดังนั้น diff ในระบบควบคุมเวอร์ชันอาจมีการ serialize ใหม่ที่ไม่เกี่ยวข้องโดย Unity

## การมีส่วนร่วม

ยินดีรับรายงานบั๊กและ pull request ที่ [Issues](https://github.com/sobaklab/prefab-override-guard/issues)

## สัญญาอนุญาต

[MIT](../../LICENSE) Copyright (c) 2026 Sobak Lab
