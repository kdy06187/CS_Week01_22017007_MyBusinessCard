# 1주차 과제 : 나만의 디지털 명함 제작기
- 이름 : 김대윤 (22017007)
- 핵심기능 : 배경색 랜덤 배경, 깃허브 연결, 사진 변경, 마우스 이벤트

## 실행 화면
<img width="1097" height="604" alt="image" src="https://github.com/user-attachments/assets/e87c8893-8acb-4582-86a7-5386dd7a1322" />


## 구현 시 어려웠던 점
- 사진에 쓸 리소스 파일을 가져오고 이를 버튼 이벤트에 등록하는 것이 까다로웠다.
  -> Resourses.resx에 등록하면 자동으로 비트맵 객체로 변환해준다.

- 주소를 연결 할 때 ```System.Diagnostics.Process.Start("URL 주소")```가 아닌
```C#
System.Diagnostics.Process.Start(
    new System.Diagnostics.ProcessStartInfo("https://github.com/kdy06187") 
    { UseShellExecute = true }
);
```
을 입력해야했다.

- 속성에 번개모양 아이콘이 이벤트 함수를 등록하는 부분인 것을 몰라 마우스 이벤트 적용을 하기 힘들었다.
