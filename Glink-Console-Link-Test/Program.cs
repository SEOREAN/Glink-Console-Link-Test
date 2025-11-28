using System;
using System.Collections.Generic;

namespace Glink_Console_Link_Test
{
    class Program
    {
        static void Main(string[] args)
        {
            // [상황 가정]
            // 사용자가 스마트폰에서 링크를 눌렀고, 
            // 안드로이드 OS가 앱을 켜면서 이 문자열을 던져줬다고 가정합니다.
            string deepLinkUrl = "https://glink.com/join?roomId=777&inviter=Seomacheon";

            Console.WriteLine("========================================");
            Console.WriteLine($"[시스템] 앱이 실행되었습니다.");
            Console.WriteLine($"[입력됨] 수신된 링크: {deepLinkUrl}");
            Console.WriteLine("========================================\n");

            // ---------------------------------------------------------
            // 1단계: 화물 검수 (Uri 객체 만들기)
            // ---------------------------------------------------------
            // C#에는 URL을 전문적으로 다루는 'Uri'라는 도구가 있습니다.
            // 문자열을 Uri 통에 넣으면 알아서 부위별로 해체해 줍니다.
            Uri myUri = new Uri(deepLinkUrl);

            // 주소(Host)가 우리 건지 확인
            if (myUri.Host != "glink.com")
            {
                Console.WriteLine("[오류] 우리 회사 화물이 아닙니다. 반송합니다.");
                return;
            }

            Console.WriteLine("[1단계] 주소 검증 완료. 화물 해체를 시작합니다...");
            Console.WriteLine($" -> 목적지(Path): {myUri.AbsolutePath}"); // "/join"
            Console.WriteLine($" -> 꼬리표(Query): {myUri.Query}");       // "?roomId=777&inviter=Seomacheon"
            Console.WriteLine();


            // ---------------------------------------------------------
            // 2단계: 내용물 분류 (파싱 Logic)
            // ---------------------------------------------------------
            // Query(꼬리표)에 붙은 ? 문자를 떼고, & 기호로 잘라냅니다.
            string queryString = myUri.Query.TrimStart('?');
            string[] parameters = queryString.Split('&');

            Dictionary<string, string> cargoManifest = new Dictionary<string, string>();

            foreach (string param in parameters)
            {
                // '=' 기호를 기준으로 이름과 값을 나눕니다. (예: roomId=777)
                string[] parts = param.Split('=');
                if (parts.Length == 2)
                {
                    string key = parts[0];   // roomId
                    string value = parts[1]; // 777
                    cargoManifest.Add(key, value);
                }
            }


            // ---------------------------------------------------------
            // 3단계: 최종 실행 (Action)
            // ---------------------------------------------------------
            Console.WriteLine("[2단계] 내용물 확인 결과:");

            if (cargoManifest.ContainsKey("roomId"))
            {
                string roomNum = cargoManifest["roomId"];
                string inviterName = cargoManifest.ContainsKey("inviter") ? cargoManifest["inviter"] : "Unknown";

                Console.WriteLine($"\n[SUCCESS] {inviterName}님의 초대로 확인되었습니다.");
                Console.WriteLine($"[이동] 플레이어를 {roomNum}번 방으로 텔레포트합니다! 🚀");
            }
            else
            {
                Console.WriteLine("\n[경고] 방 번호(roomId)가 없습니다. 로비로 이동합니다.");
            }

            Console.WriteLine("\n========================================");
        }
    }
}