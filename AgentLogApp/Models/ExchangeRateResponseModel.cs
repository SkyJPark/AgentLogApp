namespace AgentLogApp.Models
{
    public class ExchangeRateResponseModel
    {
        //통화코드조회 결과	1 : 성공, 2 : DATA코드 오류, 3 : 인증코드 오류, 4 : 일일제한횟수 마감
        public int RESULT { get; set; }
        // 통화코드
        public string CUR_UNIT { get; set; } = string.Empty;
        // 국가/통화명
        public string CUR_NM { get; set; } = string.Empty;
        // 전신환(송금) 받으실때
        public string TTB { get; set; } = string.Empty;
        //전신환(송금)보내실때
        public string String { get; set; } = string.Empty;
        // 매매 기준율
        public string DEAL_BAS_R { get; set; } = string.Empty;
        //장부가격
        public string BKPR { get; set; } = string.Empty;
        // 년환가료율
        public string YY_EFEE_R { get; set; } = string.Empty;
        //10일환가료율
        public string TEN_DD_EFEE_R { get; set; } = string.Empty;
        // 서울외국환중개 매매기준율
        public string KFTC_DEAL_BAS_R { get; set; } = string.Empty;
        // 서울외국환중개장부가격
        public string KFTC_BKPR { get; set; } = string.Empty;
    }
}