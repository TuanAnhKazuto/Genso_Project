# Sơ đồ phản ứng nguyên tố Genso

## Vòng tương sinh hiện tại

```mermaid
flowchart LR
    M[Metallic · Kim] --> A[Aqueous · Thủy]
    A --> B[Botanical · Mộc]
    B --> T[Thermal · Hỏa]
    T --> E[Telluric · Thổ]
    E --> M
```

Mũi tên biểu thị nguyên tố kỹ năng đi vào sinh ra loại mark đang có trên mục tiêu để kích hoạt phản ứng.

## Luồng xử lý kỹ năng và mark

```mermaid
flowchart TD
    A[Dùng kỹ năng] --> B{Đúng SkillPhase và đủ EC?}
    B -- Không --> C[Dừng]
    B -- Có --> D[Trừ EC và gây sát thương cơ bản]
    D --> E{Nguyên tố vào sinh mark hiện có?}
    E -- Có --> F[Tiêu thụ 1 stack mark đầu tiên phù hợp]
    F --> G[Gây thêm reactionDamage]
    E -- Không --> H{Có mark cùng loại?}
    H -- Có --> I[Thêm stack hoặc làm mới stack cũ nhất]
    H -- Không --> J{Còn chỗ cho loại mark mới?}
    J -- Có --> K[Thêm mark mới]
    J -- Không --> L[Không thêm mark]
```

Giá trị mặc định trong mã kiểm thử là 2 EC, 100 sát thương cơ bản và 50 sát thương phản ứng. Mark mặc định tối đa 3 loại, 3 stack mỗi loại, mỗi stack tồn tại 3 lượt và giảm thời lượng khi bắt đầu lượt của chủ mark. Giá trị trong Inspector có thể khác.

## Tương khắc

`ElementRelation.GetOvercomeElement` hiện khai báo Kim → Mộc, Mộc → Thổ, Thổ → Thủy, Thủy → Hỏa. Hỏa chưa có nhánh riêng và trả về chính nó. Luồng áp dụng mark hiện chỉ kiểm tra `Generates`, chưa sử dụng `Overcomes` để kích hoạt phản ứng.

Nguồn đối chiếu gồm `ElementRelation.cs`, `ElementMarkContainer.cs`, `ElementSkillTester.cs`, `TestSkillCaster.cs` và `TurnManager.cs` trong `Assets/Scripts/Battel`.
