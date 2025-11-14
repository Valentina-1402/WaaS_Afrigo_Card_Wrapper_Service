namespace API.DTOs;

public abstract class AfrigoRequest<T>
{
    public T body { get; set; }
    public string sign { get; set; }
}

public class CreateNewCardRequest : AfrigoRequest<CardRequestBody>
{

}
public class ListCardBinRequest : AfrigoRequest<CardBinBody>
{
}

public class CardRequestBody
{
    public string crd_bin { get; set; }
    public string supp_flg { get; set; }
    public string opn_fee { get; set; }
    public string an_fee { get; set; }
    public string br_no { get; set; }
    public string apply_opr { get; set; }
    public string crd_get_way { get; set; }
    public string iss_cnl_cd { get; set; }
    public string crd_typ { get; set; }
    public List<AccDataDto> acc_data_list { get; set; }
    public string id_no { get; set; }
    public string id_typ { get; set; }
    public string ci_no { get; set; }
    public string mbl_no { get; set; }
    public string bvn { get; set; }
    public string address { get; set; }
    public string email { get; set; }
    public string fst_nm { get; set; }
    public string lst_nm { get; set; }
    public string inst_id { get; set; }
    public string jrn_no { get; set; }
}

public class AccDataDto
{
    public string ac_no { get; set; }
    public string ac_typ { get; set; }
    public string ccy { get; set; }
    public string dft_flg { get; set; }
}



public class CardBinBody
{
    public string crd_prd_cod { get; set; }
    public string crd_prd_nm { get; set; }
    public string limit { get; set; }
    public string iss_cnl_cd { get; set; }
    public string pag_no { get; set; }
    public string totalrows { get; set; }
    public string jrn_no { get; set; }
    public string inst_id { get; set; }
}

public class ListCardBinResponse
{
    public List<ListCardBinData> data { get; set; }
    public string tot_rec_num { get; set; }
    public string msg_cd { get; set; }
    public string msg_inf { get; set; }
}

public class ListCardBinData
{
    public string crd_bin { get; set; }
    public string crd_prd_cod { get; set; }
    public string crd_prd_nm { get; set; }
    public string aid { get; set; }
    public string app_nm { get; set; }
    public string crd_scm { get; set; }
    public string brd_abbr { get; set; }
    public string crd_lvl { get; set; }
    public string crd_typ { get; set; }
    public string prd_typ { get; set; }
}