/****
Tran Hoang Phat - 49.01.104.107
****/

using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryDomain.Enums
{
    public enum BookStatus
    {
        // Sách đang ở trên kệ và sẵn sàng để mượn hoặc đặt chỗ.
        Available = 1,

        // Sách đã được một Reader đặt giữ chỗ (Reserved) nhưng chưa đến lấy.
        Reserved = 2,

        // Sách đang được mượn bởi một Reader.
        Loaned = 3,

        // Sách đang trong quá trình bảo trì hoặc sửa chữa (ví dụ: rách trang).
        InRepair = 4,

        // Sách đã bị thất lạc hoặc mất tích khỏi hệ thống.
        Lost = 5,

        // Sách đã quá cũ hoặc hư hỏng nặng, không còn phục vụ mượn trả.
        Discarded = 6
    }
}

