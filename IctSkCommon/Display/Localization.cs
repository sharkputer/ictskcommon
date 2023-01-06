using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Controls;

namespace IctSkCommon.Display
{
    public class TelerikLocalization
    {
        /// <summary>
        /// 한국어
        /// </summary>
        public class KR : LocalizationManager
        {
            public override string GetStringOverride(string key)
            {
                switch (key)
                {
                    #region [ RadWindow ]

                    case "Close":
                        return "닫기";
                    case "Maximize":
                        return "최대화";
                    case "Restore":
                        return "이전 크기로 복원";
                    case "Minimize":
                        return "최소화";

                    #endregion

                    #region [ RadGridView Filter]
                    case "GridViewClearFilter":
                        return "필터 지우기";
                    case "GridViewFilter":
                        return "필터링";
                    case "GridViewFilterAnd":
                        return "그리고";
                    case "GridViewFilterContains":
                        return "포함";
                    case "GridViewFilterDoesNotContain":
                        return "포함하지 않음";
                    case "GridViewFilterEndsWith":
                        return "로 끝나다";
                    case "GridViewFilterIsContainedIn":
                        return "에 포함";
                    case "GridViewFilterIsEqualTo":
                        return "같음";
                    case "GridViewFilterIsGreaterThan":
                        return "보다 큼";
                    case "GridViewFilterIsGreaterThanOrEqualTo":
                        return "보다 크거나 같음";
                    case "GridViewFilterIsNotContainedIn":
                        return "에 포함하지 않음";
                    case "GridViewFilterIsLessThan":
                        return "보다 작음";
                    case "GridViewFilterIsLessThanOrEqualTo":
                        return "보다 작거나 같음";
                    case "GridViewFilterIsNotEqualTo":
                        return "같지 않음";
                    case "GridViewFilterMatchCase":
                        return "대소문자 구분";
                    case "GridViewFilterOr":
                        return "또는";
                    case "GridViewFilterSelectAll":
                        return "모두 선택";
                    case "GridViewFilterShowRowsWithValueThat":
                        return "다음 조건에 해당하는 행 표시 : ";
                    case "GridViewFilterStartsWith":
                        return "로 시작";
                    case "GridViewFilterIsNull":
                        return "NULL";
                    case "GridViewFilterIsNotNull":
                        return "NULL이 아님";
                    case "GridViewFilterIsEmpty":
                        return "비어 있음";
                    case "GridViewFilterIsNotEmpty":
                        return "비어 있지 않음";
                    #endregion

                    #region [ RadRibbonWindow ]

                    case "RibbonWindowClose":
                        return "닫기";
                    case "RibbonWindowMaximize":
                        return "최대화";
                    case "RibbonWindowMinimize":
                        return "최소화";
                    case "RibbonWindowRestoreDown":
                        return "이전 크기로 복원";

                    #endregion

                    #region [ RadPropertyGrid ]

                    case "Key":
                        return "값";

                    case "Categorize":
                        return "카테고리 순서";

                    case "Alphabetical":
                        return "가나다 순서";

                    #endregion

                    #region [ RadDateTimePicker ]

                    case "EnterDate":
                        {
                            return "일정 입력";
                        }

                    case "Error":
                        {
                            return "오류 발생";
                        }

                    case "Today":
                        {
                            return "오늘";
                        }

                    #endregion
                }


                return base.GetStringOverride(key);
            }
        }
    }
}
