"""비목과 금액을 받아 1회 한도를 넘는지 계산한다(예시 한도).

사용법: python limit_check.py 음식점 320000
"""
import sys

LIMITS = {"음식점": 300_000, "숙박": 150_000, "문구": 100_000}

sys.stdout.reconfigure(encoding="utf-8")
category, amount = sys.argv[1], int(sys.argv[2].replace(",", ""))
limit = LIMITS.get(category)
if limit is None:
    print(f"확인 필요: '{category}' 한도가 정해져 있지 않습니다.")
elif amount > limit:
    print(f"부적합: {category} {amount:,}원은 한도 {limit:,}원을 {amount - limit:,}원 넘습니다.")
else:
    print(f"적합: {category} {amount:,}원은 한도 {limit:,}원 이내입니다.")
