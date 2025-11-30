using System.ComponentModel.DataAnnotations; // [필수] 이 도구를 꺼내야 딱지를 붙일 수 있습니다.

namespace Glink_MVC_Training.Models
{
    public class PostViewModel
    {
        public int No { get; set; }

        // [Required]: 이거 안 채우면 불량품이야!
        // ErrorMessage: 불량품일 때 이렇게 말해줘.
        [Required(ErrorMessage = "제목은 필수입니다.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "작성자를 입력해주세요.")]
        public string Writer { get; set; }

        public string CreateDate { get; set; }
    }
}