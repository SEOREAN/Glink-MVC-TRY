using System.Diagnostics;
using Glink_MVC_Training.Models;
using Microsoft.AspNetCore.Mvc;
//using System.Linq;

namespace Glink_MVC_Training.Controllers
{
    public class HomeController : Controller
    {
        // [중요] 함수 밖으로 뺐습니다! 그리고 'static'을 붙였습니다.
        // static의 의미: "이 서버가 켜져 있는 동안, 모든 사용자가 이 리스트 하나를 공유한다." (공용 냉장고)
        private static List<PostViewModel> _postList = new List<PostViewModel>();

        // 생성자: 서버가 처음 켜질 때 딱 한 번만 실행해서 샘플 데이터 넣어둠
        static HomeController()
        {
            for (int i = 1; i <= 3; i++) // 3개만 넣어둡시다
            {
                _postList.Add(new PostViewModel
                {
                    No = i,
                    Title = $"샘플 데이터 {i}",
                    Writer = "관리자",
                    CreateDate = DateTime.Now.ToString("yyyy-MM-dd")
                });
            }
        }

        // 1. 목록 보기
        public IActionResult Index()
        {
            // 원본(_postList)은 그대로 두고,
            // 번호(No)를 기준으로 내림차순(Descending) 정렬해서 가져와라!
            var sortedList = _postList.OrderByDescending(x => x.No).ToList();

            // 정렬된 리스트를 View로 보냅니다.
            return View(sortedList);
        }

        // 2. 글쓰기 화면 (그대로 둠)
        public IActionResult Create()
        {
            return View();
        }

        // 3. 글쓰기 저장 (수정됨!)
        [HttpPost]
        public IActionResult Create(PostViewModel model)
        {
            // [검문] ModelState.IsValid: "모델의 규칙(Required)을 다 지켰습니까?"
            // 만약 규칙을 어겼다면(!IsValid)
            if (!ModelState.IsValid)
            {
                // 저장하지 말고, 다시 글쓰기 화면(View)으로 돌려보냅니다.
                // 이때 사용자가 입력했던 model을 그대로 돌려줘야, 썼던 내용이 안 날아갑니다.
                return View(model);
            }

            // V에서 온 데이터(M)를 C의 공용 리스트에 진짜로 추가합니다.

            // (1) 번호 매기기 (마지막 번호 + 1)
            // 리스트가 비어있으면 1번, 아니면 마지막 번호 + 1
            model.No = _postList.Count == 0 ? 1 : _postList.Max(x => x.No) + 1;

            // (2) 날짜 찍기
            model.CreateDate = DateTime.Now.ToString("yyyy-MM-dd");

            // (3) 공용 리스트에 추가 (Add)
            _postList.Add(model);

            // (4) 저장 후 목록으로 이동
            return RedirectToAction("Index");
        }

        // 4. 상세 보기 (수정됨!)
        public IActionResult Detail(int noteNo)
        {
            // 아까는 가짜 데이터를 만들었지만, 이제는 진짜 리스트에서 찾습니다.
            // Find: 리스트에서 조건(x.No == noteNo)에 맞는 녀석을 찾아라!
            var note = _postList.Find(x => x.No == noteNo);

            return View(note);
        }

        // 5. 수정 화면 열기 (기존 데이터를 보여줘야 함)
        public IActionResult Edit(int noteNo)
        {
            // 공용 리스트에서 해당 번호의 글을 찾습니다.
            var note = _postList.Find(x => x.No == noteNo);

            // 찾은 데이터를 들고 Edit(뷰)로 갑니다.
            return View(note);
        }
        // 6. 진짜로 수정하기 (Post)
        [HttpPost]
        public IActionResult Edit(PostViewModel model)
        {
            // 1. 우리가 수정해야 할 원본 글을 리스트에서 찾습니다.
            // (숨겨서 가져온 model.No를 이용합니다)
            var existingNote = _postList.Find(x => x.No == model.No);

            // 2. 찾은 글의 제목을, 사용자가 입력한 제목(model.Title)으로 덮어씁니다.
            existingNote.Title = model.Title;

            // (작성자는 readonly라 안 바뀌었겠지만, 혹시 모르니 덮어쓰지 맙시다.)

            // 3. 수정이 끝났으니 다시 '상세 보기' 화면으로 보내줍니다.
            return RedirectToAction("Detail", new { noteNo = model.No });
        }

        // 7. 삭제하기 (Delete)
        [HttpPost] // 중요: 데이터를 삭제하는 건 POST 방식으로 해야 안전합니다.
        public IActionResult Delete(int noteNo)
        {
            // 1. 지울 녀석을 찾습니다.
            var note = _postList.Find(x => x.No == noteNo);

            // 2. 리스트에서 제거합니다. (Remove)
            if (note != null)
            {
                _postList.Remove(note);
            }

            // 3. 지웠으니까 목록으로 돌아갑니다.
            return RedirectToAction("Index");
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
