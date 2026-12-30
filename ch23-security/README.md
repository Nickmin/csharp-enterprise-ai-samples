# 23장. 보안과 권한

위험한 도구는 승인을 받고, 사용자마다 볼 수 있는 것을 나누고, 밖으로 나가는 글을 거릅니다.

| 예제 | 책에서 | 제목 | 파일 | 준비할 것 |
|---|---|---|---|---|
| 23-1 | 23-02절 310쪽 | 승인을 받아야 실행되는 도구 | [Ex23_01_ApprovalFlow.cs](console/Ex23_01_ApprovalFlow.cs) | Ollama(도구 호출을 지원하는 모델) |
| 23-2 | 23-03절 313쪽 | 윈도 인증과 정책으로 채팅 API 보호하기 | [Program.cs](web-auth/Program.cs) | IIS Express, Ollama |
| 23-3 | 23-03절 314쪽 | 도구 안에서 사용자 권한 확인하기 | [Ex23_03_ExpenseTools.cs](console/Ex23_03_ExpenseTools.cs) | **없음** |
| 23-4 | 23-04절 316쪽 | 외부 AI 앞에 세운 전송 관문 | [Ex23_04_EgressGate.cs](console/Ex23_04_EgressGate.cs) | **없음** |
| 23-5 | 23-04절 317쪽 | 채팅 클라이언트에 Purview 정책 검사 붙이기 | [Ex23_05_PurviewChat.cs](console/Ex23_05_PurviewChat.cs) | Microsoft Purview, 외부 AI |

실행(저장소 맨 위 폴더에서):

```powershell
dotnet run --project ch23-security/console -- 23-3
```

끝의 번호를 바꾸면 다른 예제가 실행되고, 번호를 빼면 목록이 나옵니다.

## 알아 둘 점

- 예제 23-2는 윈도 인증을 쓰므로 Visual Studio에서 `Ch23.WebAuth`를 [IIS Express]로 실행합니다.
- 예제 23-3의 부서와 지출결의는 지어낸 것입니다.

`준비할 것`의 Ollama와 설정값은 [맨 위 README](../README.md)에 있습니다.
