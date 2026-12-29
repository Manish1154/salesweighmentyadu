using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml.Serialization;
using VibrantLib.Classes.oracle;
using VibrantLib.Classes.Tool;
using VibrantLib.Classes.Weighment;

namespace VibrantLib.Classes
{
    public class GWControl
    {
        static List<ParameterLimit> objList = new List<ParameterLimit>();

        public GWControl()
        {

        }
        //54,58,61,63,64,104,106,107,155,204,207,210,212,213,256,257,262
        //254,
        #region Basic Control
        public static int ShiftStartTime { get; set; }
        public static int ShiftHour { get; set; }
        public static TimeSpan CheDateTime { get; set; }
        public static DateTime SEASONSTARTDATE { get; set; }
        public static string FONTFAMILY { get; set; }
        public static string SAP_URL { get; set; }
        public static string SAP_Authorization { get; set; }
        public static int FONTSIZE { get; set; }
        public static string FTPIP { get; set; }
        public static string FTPUSER { get; set; }
        public static string FTPPASSWORD { get; set; }
        public static string VLCFRONT { get; set; }
        public static string VLCBACK { get; set; }
        public static string IMAGE_FOLDER_PATH { get; set; }
        public static string SEASON { get; set; }
        public static string UNIT_NAME { get; set; }
        public static int SubDelMode { get; set; }

        public static string HeaderName = "BINDALS PAPERS MILLS LIMITED ";
        public static string RFTAG = "";
        public static DateTime dtLastRFReadTime = new DateTime(2000, 1, 1);
        public static string ANRTRUCK_NUMBER { get; set; }

        #endregion

        #region Kanta Control
        public static int KANTA_COUNTERNO { get; set; }
        public static string KANTA_NAME { get; set; }
        public static int KANTA_CAMERA_MODE { get; set; }
        public static string KANTA_CameraI_User { get; set; }
        public static string KANTA_CameraI_Pass { get; set; }
        public static string KANTA_CameraI_IP { get; set; }
        public static string KANTA_CameraII_User { get; set; }
        public static string KANTA_CameraII_Pass { get; set; }
        public static string KANTA_CameraII_IP { get; set; }
        public static string KANTA_IP { get; set; }
        public static string KANTA_COMPUTERNAME { get; set; }
        public static int KANTA_PTOKEN { get; set; }
        public static int KANTA_PGROSS { get; set; }
        public static int KANTA_PTARE { get; set; }
        public static int KANTA_PEXITCOUNTER { get; set; }
        public static int KANTA_CTOKEN { get; set; }
        public static int KANTA_CGROSS { get; set; }
        public static int KANTA_CTARE { get; set; }
        public static int KANTA_CEXITCOUNTER { get; set; }
        public static string KANTA_WEIGHTPORTNAME { get; set; }
        public static string KANTA_BUTTONPORTNAME { get; set; }
        public static string KANTA_LPTPURCHASE { get; set; }
        public static string KANTA_LPTCENTRE { get; set; }
        public static int KANTA_BAUDRATE { get; set; }
        public static int KANTA_DIGITIZERTYPE { get; set; }
        public static int KANTA_TOKWB { get; set; }
        public static int KANTA_SPECIAL_VILL_ALLOW { get; set; }
        public static int KANTA_SEQ_FREE { get; set; }
        public static int KANTA_VOICE { get; set; }
        public static int KANTA_DIGITIZER_OFFLINE { get; set; }
        public static int KANTA_XP_SYSTEM { get; set; }
        public static int KANTA_PROCEED_BTN { get; set; }
        public static int DEVLOPMENT_MODE { get { return 0; } set { } }
        public static string KANTA_TRAFFICLIGHT_PORT { get; set; }
        public static int KANTA_TRAFFIC_LIGHT_IMPLEMENT { get; set; }
        public static int KANTA_GRAPHICS_PRINT { get; set; }
        public static int KANTA_AI { get; set; }
        public static string KANTA_AI_API_URL { get; set; }

        #endregion

        #region Rate
        public static Double UP_SMP_EARLY_RATE { get; set; }
        public static Double UP_SMP_GENERAL_RATE { get; set; }
        public static Double UP_SMP_REJECTED_RATE { get; set; }
        public static Double UP_TOT_EARLY_RATE { get; set; }
        public static Double UP_TOT_GENERAL_RATE { get; set; }
        public static Double UP_TOT_REJECTED_RATE { get; set; }
        public static Double BIHAR_SMP_EARLY_RATE { get; set; }
        public static Double BIHAR_SMP_GENERAL_RATE { get; set; }
        public static Double BIHAR_SMP_REJECTED_RATE { get; set; }
        public static Double BIHAR_TOT_EARLY_RATE { get; set; }
        public static Double BIHAR_TOT_GENERAL_RATE { get; set; }
        public static Double BIHAR_TOT_REJECTED_RATE { get; set; }
        public static Decimal JOONA_PERCENT { get; set; }
        #endregion

        #region SystemInfo       
        public static string MACAddress { get; set; }
        public static string LocalIPAddress { get; set; }
        public static string InternetIP { get; set; }
        public static string HostName { get; set; }
        public static string CPUID { get; set; }
        public static string HDID { get; set; }

        #endregion

        #region Purchase Token
        public static int KACHA_TOKEN_IMPLEMENT { get; set; }//1
        public static int KACHA_TOKEN_SEQUANCE { get; set; }//2
        public static int KACHA_TOKEN_JUMP { get { return SetData(3); } set { } }//3
        public static int Allowed_KACHA_TokenNumber { get { return SetData(4); } set { } }//4
        public static int FACTORY_VEHCLE_NO_IMPLEMENT { get; set; }//5        
        public static int UPDATE_PLANT_TYPE_BY_USER { get; set; }//6
        public static int UPDATE_VARIETY_GROUP_BY_USER { get; set; }//7
        public static int MILL_GATE_CODE { get; set; }//8
        public static int BAD_CANE_LIMIT_IMPLEMENT { get; set; }//9
        public static int BAD_CANE_MAXIMUM_LIMIT { get; set; }//10
        public static int TRACTOR_MAKE_IMPLEMENT { get; set; }//11                                                        
        public static int PURCHY_VALID_DAYS { get { return SetData(12); } set { } }//12
        public static int PURCHY_ADVANCE_DAYS { get; set; }//13
        public static int ALLOW_PRINT_TOKEN { get; set; }//14
        public static int CANE_BRINGING_DATE_CHECK { get; set; }//15
        public static int SHIFT_TIMING_IMPLEMENT { get { return SetData(16); } set { } }//16
        public static int SHIFT_TIMING_VARY_FROM { get { return SetData(17); } set { } }//17
        public static int SHIFT_FREE_TIME_FROM { get { return SetData(18); } set { } }//18
        public static int SHIFT_FREE_TIME_TILL { get { return SetData(19); } set { } }//19
        public static int SHIFT_TIMING_VARY_TO { get { return SetData(20); } set { } }//20
        public static int TOKEN_MODE_CHANGE { get; set; }//21        
        public static int TOKEN_MODE_WEBRIDGE_GROUP { get; set; }//22
        public static int BINDING_FLAG_IMPLEMENT { get; set; }//23
        public static int DISPLAY_TOKEN_WEIGHT { get; set; }//24
        public static int VARIETY_CHECKER_IMPLEMENT { get; set; }//25
        public static int FREE_PURCHY_IMPLEMENT { get; set; }//26
        public static int FREE_PURCHY_SOC_AND_VILLAGE_SOC_CHECK { get; set; }//27
        public static int TRUCK_NO_REQUIRED { get; set; }//28
        public static int FACTORY_VEHCLE_MAX { get; set; }//29
        public static int FACTORY_VEHCLE_MIN_TIME_DIFF_TARE_TO_TOKEN { get { return SetData(30); } set { } } //30
        public static int TRUCK_TROLLY_NO_IMPLEMENT { get; set; } //31
        public static int DRIVER_NAME_IMPLEMENT { get; set; } //32
                                                              // public static Int64 ALLOW_INDENNO_GATE_WEIGHTMENT { get; set; } //33
        public static int BURNT_INDENNO_CHECK { get; set; } //34
        public static int FREE_PURCHY_CANE_BRINGING_DATE { get; set; } //35
        public static int FREE_PURCHY_MODE_UPDATE { get; set; } //36

        public static int PURCHY_VALID_DAYS_BIHAR { get; set; } //37
        public static int PURCHY_ADVANCE_DAYS_BIHAR { get; set; } //38
        public static int INDENT_EXPIRE_ALLOW_HOURS { get; set; } //39


        #endregion

        #region PURCHASE GROSS
        public static int TOKEN_TO_GROSS_TIME_CHECK_IMPLEMENT { get; set; }//51
        public static int TOKEN_TO_GROSS_TIME_MINIMUM_MINUTS { get { return SetData(52); } set { } }//52
        public static int TOKEN_TO_GROSS_TIME_MAXIMUM_MINUTS { get { return SetData(53); } set { } }//53
        public static int BURNT_CANE_HADA_FREE { get; set; }//54
        public static int PURCHASE_TOKEN_TO_GROSS_SEQUANCE_IMPLEMENT { get { return SetData(55); } set { } }//55
        public static int PURCHASE_TOKEN_TO_GROSS_JUMP_ALLOWED_CART { get { return SetData(56); } set { } }//56
        public static int PURCHASE_TOKEN_TO_GROSS_JUMP_ALLOWED_TROLLEY { get { return SetData(57); } set { } }//57
        public static int ALLOWED_TOKEN_NUMBER_TOKEN_TO_GROSS_SEQUANCE_CHECK { get; set; }//58
        public static int PURCHASE_GROSS_CONSECUTIVE_WEIGHT_CHECK_IMPLEMENT { get; set; }//59
        public static int PURCHASE_GROSS_CONSECUTIVE_WEIGHT_IN_KG { get { return SetData(60); } set { } }//60
        public static int ALLOW_PURCHASE_GROSS_CONSECUTIVE_WEIGHT_TKENNO { get; set; }//61
        public static int PURCHASE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT { get; set; }//62
        public static int ALLOW_PURCHASE_TKENNO_FOR_GROSS_HADA_MIN_WEIGHT_CHECK { get; set; }//63
        public static int ALLOW_PURCHASE_TKENNO_FOR_GROSS_HADA_MAX_WEIGHT_CHECK { get; set; }//64
        public static int PURCHASE_MAXIMUM_CART_OR_TROLLEY_AT_DONGA_IMPLEMENT { get; set; }//65
        public static int PURCHASE_MAXIMUM_CART_AT_DONGA { get { return SetData(66); } set { } }//66
        public static int PURCHASE_MAXIMUM_TROLLEY_AT_DONGA { get { return SetData(67); } set { } }//67
        public static int ALLOW_PRINT_GROSS { get; set; }//68
        public static int GROSS_MODE_WEBRIDGE_VALIDATE { get; set; }//69
        public static int PURCHASE_TOKEN_TO_GROSS_JUMP_BACK_ALLOWED_CART { get { return SetData(70); } set { } }//70
        public static int PURCHASE_TOKEN_TO_GROSS_JUMP_BACK_ALLOWED_TROLLEY { get { return SetData(71); } set { } }//71
        public static int PURCHASE_TOKEN_TO_GROSS_JUMP_For_ALLOWED_TRACTORCART { get { return SetData(72); } set { } }//72
        public static int PURCHASE_TOKEN_TO_GROSS_JUMP_BACK_ALLOWED_TRACTORCART { get { return SetData(73); } set { } }//73
        public static int PURCHASE_MAXIMUM_TRACTORCART_AT_DONGA { get { return SetData(74); } set { } }//74
        public static int PURCHASE_GROSS_EXIT_GATE_IMPLEMENT { get; set; }//75
        public static int PURCHASE_GROSS_EXIT_GATE_PRINT { get; set; }//76
        public static int PURCHASE_GROSS_TROLLEY_MAKE_UPDATE { get; set; }//77
        public static int PURCHASE_GROSS_TRAFFIC_LIGHT { get; set; } //78
        #endregion

        #region PURCHASE TARE
        public static int GROSS_TO_TARE_TIME_CHECK_IMPLEMENT { get; set; }//101
        public static int GROSS_TO_TARE_TIME_MINIMUM_MINUTS { get { return SetData(102); } set { } }//102
        public static int GROSS_TO_TARE_TIME_MAXIMUM_MINUTS { get { return SetData(103); } set { } }//103
        //public static int ALLOWED_TOKEN_NUMBER_GROSS_TO_TARE_TIME_CHECK { get; set; }//104
        public static int PURCHASE_MAXIMUM_EXIT_COUNTER_TIME_MINUTE { get { return SetData(104); } set { } }//104
        public static int PURCHASE_TARE_HADA_WEIGHT_CHECK_IMPLEMENT { get; set; }//105
        public static int ALLOW_PURCHASE_TKENNO_FOR_TARE_HADA_MIN_WEIGHT_CHECK { get; set; }//106
        public static int ALLOW_PURCHASE_TKENNO_FOR_TARE_HADA_MAX_WEIGHT_CHECK { get; set; }//107
        public static int PURCHASE_PRINT_ON_TARE { get; set; }     //108   
        public static int PURCHASE_EXIT_COUNTER_IMPLEMENT { get; set; } //109
        public static int ALLOW_PRINT_TARE_ON_EXIT { get; set; } //110
        public static int DONGA_STUMPING_CHECK_IMPLEMENT { get; set; } //111
        public static int TARE_MODE_WEBRIDGE_VALIDATE { get; set; } //112
        public static int ALLOW_PURCHASE_TKENNO_REPRINT { get { return SetData(113); } set { } } //113
        public static int TARE_PRE_PRINTED_SLIP { get; set; } //114
        public static int MILL_NO_IMPLEMENT { get; set; } //115
        public static int MILL_NO_MAXIMUM { get; set; } //116
        public static int GROWER_TROLLEY_TARE_DIFF_CHECK_IMPLEMENT { get { return SetData(117); } set { } } //117
        public static int GROWER_TROLLEY_TARE_DIFF_KG { get { return SetData(118); } set { } } //118
        public static int PURCHSE_TARE_TRAFFIC_LIGHT { get; set; } //119

        #endregion

        #region CENTRE TOKEN
        public static int CENTRE_TOKEN_CENTRE_TRUCK_CARD_MODE { get; set; } //151       
        public static int CENTRE_TOKEN_CHALLAN_VALID_DAYS { get { return SetData(152); } set { } } //152
        public static int CENTRE_TOKEN_HHT_CHALLAN_IMPLIMENTED { get { return SetData(153); } set { } } //153
        public static int CENTRE_TRUCK__MIN_TIME_DIFF_TARE_TO_TOKEN { get { return SetData(154); } set { } } //154
        public static int CENTRE_TOKEN_ALLOW_TRUCK_MIN_TIME_DIFF_TARE_TO_TOKEN { get; set; } //155
        public static int CENTRE_TOKEN_KACHA_TOKEN_IMPLEMENT { get; set; } //156
        public static int CENTRE_TOKEN_KACHA_TOKEN_SEQUANCE_IMPLEMENT { get; set; } //157
        public static int CENTRE_TOKEN_KACHA_TOKEN_JUMP_ALLOWED { get { return SetData(158); } set { } } //158
        public static int CENTRE_TOKEN_ALLOWED_KACHA_TOKEN_NUMBER { get { return SetData(159); } set { } } //159
        public static int CENTRE_FACTORY_VEHCLE_NO_IMPLEMENT { get; set; } //160
        public static int ALLOW_PRINT_TTOKEN { get; set; } //161
        public static int CENTRE_TOKEN_MODE_WEBRIDGE_VALIDATE { get; set; } //162
        public static int CENTRE_TOKEN_ST_CHALLAN_VALIDATE { get { return SetData(163); } set { } } //163
        public static int CENTRE_TOKEN_UPDATE_TRUCK_NO { get; set; } //164
        public static int CENTRE_TOKEN_UPDATE_CENTRE_CLERK { get; set; } //165
        public static int CENTRE_TOKEN_UPDATE_TARNSPOTER { get; set; } //166
        public static int CENTRE_TOKEN_UPDATE_LOADER { get; set; } //167
        public static int CENTRE_TOKEN_UPDATE_DISPACH_DATE { get; set; } //168
        public static int CENTRE_TOKEN_UPDATE_DISPACHTIME { get; set; } //169
        public static int CENTRE_TOKEN_UPDATE_ARRIVAL_DATE { get; set; } //170
        public static int CENTRE_TOKEN_UPDATE_ARRIVAL_TTIME { get; set; } //171
        public static int CENTRE_TOKEN_UPDATE_NILL_TRIP { get; set; } //172
        public static int CENTRE_TOKEN_UPDATE_PROT_NILL { get; set; } //173
        public static int CENTRE_TOKEN_UPDATE_CENTRE_BAL { get; set; } //174
        public static int CENTRE_TOKEN_BINDING_FLAG_IMPLEMENT { get; set; } //175   
        public static int CENTRE_TOKEN_UPDATE_DRIVER_NAME { get; set; } //176

        #endregion

        #region CENTRE GROSS
        public static int CENTRE_TOKEN_TO_GROSS_TIME_CHECK_IMPLEMENT { get; set; } //201
        public static int CENTRE_TOKEN_TO_GROSS_TIME__MINIMUM_MINUTS { get { return SetData(202); } set { } } //202      
        public static int CENTRE_TOKEN_TO_GROSS_TIME__MAXIMUM_MINUTS { get { return SetData(203); } set { } } //203
        public static int CENTRE_ALLOWED_TOKEN_NUMBER_TOKEN_TO_GROSS_TIME_CHECK { get; set; } //204
        public static int CENTRE_TOKEN_TO_GROSS_SEQUANCE_IMPLEMENT { get; set; } //205
        public static int CENTRE_TOKEN_TO_GROSS_TRUCK_JUMP_ALLOWED { get { return SetData(206); } set { } } //206
        public static int CENTRE_ALLOWED_TOKEN_NUMBER_TOKEN_TO_GROSS_SEQUANCE_CHECK { get; set; } //207
        public static int CENTRE_GROSS_CONSECUTIVE_WEIGHT_CHECK_IMPLEMENT { get; set; } //208
        public static int CENTRE_GROSS_CONSECUTIVE_WEIGHT_IN_KG { get { return SetData(209); } set { } } //209
        public static int CENTRE_ALLOW_GROSS_CONSECUTIVE_WEIGHT_TKENNO { get; set; } //210
        public static int CENTRE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT { get; set; } //211
        public static int CENTRE_ALLOW__TOKEN_FOR_GROSS_HADA_MIN_WEIGHT_CHECK { get; set; } //212
        public static int CENTRE_ALLOW_TKENNO_FOR_GROSS_HADA_MAX_WEIGHT_CHECK { get; set; } //213
        public static int CENTRE_MAXIMUM_TRUCK_AT_DONGA_IMPLEMENT { get; set; } //214
        public static int CENTRE_MAXIMUM_TRUCK_AT_DONGA { get { return SetData(215); } set { } } //215
        public static int ALLOW_PRINT_TGROSS { get; set; } //216
        public static int CENTRE_GROSS_MODE_WEBRIDGE_VALIDATE { get; set; } //217
        public static int CENTRE_TOKEN_TO_GROSS_TRUCK_BACK_JUMP_ALLOWED { get { return SetData(218); } set { } } //218
        public static int CENTRE_TOKEN_TO_GROSS_TRALA_FORNT_JUMP_ALLOWED { get { return SetData(219); } set { } } //219
        public static int CENTRE_TOKEN_TO_GROSS_TRALA_BACK_JUMP_ALLOWED { get { return SetData(220); } set { } } //220
        public static int CENTRE_MAXIMUM_TRALA_AT_DONGA { get { return SetData(221); } set { } } //221
        public static int CENTRE_GROSS_TRAFFIC_LIGHT { get; set; } //222
        #endregion

        #region CENTRE TARE
        public static int CENTRE_GROSS_TO_TARE_TIME_CHECK_IMPLEMENT { get; set; } //251
        public static int CENTRE_GROSS_TO_TARE_TIME_MINIMUM_MINUTS { get { return SetData(252); } set { } } //252
        public static int CENTRE_GROSS_TO_TARE_TIME_MAXIMUM_MINUTS { get { return SetData(253); } set { } } //253
        public static int CENTRE_WEIGHT_NOT_SHOW_ON_EXIT_COUNTER { get; set; } //254
        public static int CENTRE_TARE_HADA_WEIGHT_CHECK_IMPLEMENT { get; set; } //255
        //public static int CENTRE_ALLOW__TKENNO_FOR_TARE_HADA_MIN_WEIGHT_CHECK { get; set; } //256
        public static int CENTRE_MAXIMUM_EXIT_COUNTER_TIME_MINUTE { get { return SetData(256); } set { } } //256
        public static int CENTRE_ALLOW_TKENNO_FOR_TARE_HADA_MAX_WEIGHT_CHECK { get; set; } //257
        public static int CENTRE_PRINT_ON_TARE { get; set; } //258
        public static int CENTRE_EXIT_COUNTER_IMPLEMENT { get; set; } //259
        public static int CENTRE_STANDARD_TARE_WEIGHT_IMPLEMENT { get; set; }//260
        public static int CENTRE_STANDARD_TARE_WEIGHT_IN_KG { get { return SetData(261); } set { } } //261
        public static int CENTRE_ALLOW_STANDARD_TARE_WEIGHT_CHECK_TOKEN_NO { get; set; } //262
        public static int ALLOW_PRINT_TTARE_ON_EXIT { get; set; } //263
        public static int CENTRE_TARE_MODE_WEBRIDGE_VALIDATE { get; set; } //264
        public static int ALLOW_CENTRE_TKENNO_REPRINT { get { return SetData(265); } set { } } //265
        public static int CENTRE_TARE_UNLOAD_MST { get; set; } //266
        public static int CENTRE_TARE_TRAFFIC_LIGHT { get; set; } //267

        #endregion

        #region Comman Parameter
        public static int IMAGE_COMPRESS_PERCENT { get; set; } //501
        public static int CHECK_IMAGE_TRANSFER_BEFORE_SAVE_TRAN { get; set; } //502
        public static int AUDIT_LOG_IMPLEMENT { get; set; } //503
        public static int AUDIT_MINIMUM_WEIGHT_IN_KG { get; set; } //504
        public static int MANUAL_WEIGHTMENT { get; set; }//505
        public static int DBQUERY_LOG { get; set; }//506    
        public static int DIGITIZER_ONLINE { get; set; }//507
        public static int SMART_MIN_WEIGHT { get; set; }//508
        public static int MANUAL_WEIGHT_SPEAK { get; set; }//509
        public static int ABNORMAL_RIGHTS_IMPLEMENT { get; set; }//510
        public static int ABNORMAL_APP_BY_RIGHTS_IMPLEMENT { get; set; }//511
        public static int APP_BY_2_IMPLEMENT { get; set; }//512
        public static int FACTORY_CODE { get; set; }//513
        public static int UGC_IMPLEMENT { get; set; }//514
        public static int UGC_DSPLAY { get; set; }//515
        public static int F10_ACTIVE { get; set; }//516

        public static int WRITE_WEIGHT_ON_IMAGE_IMPLEMENT { get; set; }//517
        public static int ABNORMAL_CANEINCHARGE_RIGHTS_IMPLEMENT { get; set; }//518
        public static int ABNORMAL_CANEGM_RIGHTS_IMPLEMENT { get; set; }//519

        public static string UHFNO1 { get; set; }

        public static int UHF_LIMIT { get; set; }

        public static string UHFNO2 { get; set; }
        public static int GreenButtonPressed { get; set; }
        public static int SensorWFLG { get; set; }



        #endregion

        #region PressMud

        public static int TOTAL_BOOKING_LIMIT_FOR_A_SEASON { get; set; } //301
        public static int TOTAL_BOOKING_LIMIT_IN_QTLS_FOR_A_DATE { get; set; }//302
        public static int MAX_QTY_OF_BASIC_QUOTA_PERCENT { get; set; }//303
        public static int MIN_BASIC_QUOTA_ENTITLE { get; set; }//304
        public static int MINIMUM_BOOKED_QTY { get; set; }//305
        public static int MAXIMUM_BOOKED_QTY { get; set; }//306
        public static int ADVANCE_DAYS_FOR_BOOKING { get; set; }//307
        public static int DAY_OFF_1_TO_7_SUNDAY_TO_SATURDAY { get; set; }//308
        public static int BOOKING_TIME_START { get; set; }//309
        public static int BOOKING_TIME_END { get; set; }//310
        public static int PRESSMUD_LEFT_QUANTITY { get; set; }//311
        public static int PRESSMUD_FOC_Allow { get { return SetData(312); } set { } }//312
        public static int PRESSMUD_MAX_FOC_TOKEN_PER_GROWER { get; set; }//313
        //

        #endregion

        #region Other Weightment
        public static int OTH_TRUCK_STANDARD_TARE_WEIGHT_IN_KG { get { return SetData(351); } set { } } //351
        public static int OTH_PP_50_KG_BAG_WEIGHT_IN_GRAM { get; set; } //352
        public static int OTH_PP_100_KG_BAG_WEIGHT_IN_GRAM { get; set; } //353
        public static int OTH_ALLOW_SUGAR_WEIGHT_DIFF_IN_KG { get { return SetData(354); } set { } } //354     
        public static int OTH_DISPLAY_SUGAR_BAG_WEIGHT { get; set; } //355
        public static int OTH_PARTY_MASTER_IMPLEMENT { get; set; } //356
        public static int OTH_MAX_TIME_GAP_BETWEEN_TOKEN_TO_FIRST_WEIGHT_IN_MINUTES { get { return SetData(357); } set { } } //357
        public static int OTH_MAX_TIME_GAP_BETWEEN_FIRST_TO_SECOND_WEIGHT_IN_MINUTES { get { return SetData(358); } set { } } //358
        public static int OTH_TOKEN_IMPLEMENT { get; set; } //359
        public static int OTH_TOKEN_PRINT_IMPLEMENT { get; set; } //360
        public static int OTH_DIRECT_PRINT_ON_TOKEN_IMPLEMENT { get; set; } //361
        public static int OTH_DIRECT_PRINT_ON__WEIGHT_IMPLEMENT { get; set; } //362
        public static int OTH_MANUAL_TOKEN_IMPLETEMENT { get; set; } //363      
        public static int OTH_DOUBLE_STEP_VALIDATION_IMPLEMENT { get; set; } //364 
        public static int OTH_ASK_FOR_REPRINT_ON_TOKEN { get; set; } //365
        public static int OTH_ASK_FOR_REPRINT_ON_WEIGHT { get; set; } //366
        public static int OTH_CRUSHING_DATE_IMPLEMENT { get; set; } //367 
        public static int OTH_WEIGHT_PRINT_MODE { get; set; } //368
        public static int OTH_SUGAR_WEIGHT_ABNORMAL_IMPLEMENT { get; set; } //369
        public static int OTH_ABNORMAL_RIGHTS_IMPLEMENT { get; set; }//370
        public static int OTH_ALLOW_SUGAR_WEIGHT_DIFF_IN_KG_2 { get { return SetData(371); } set { } }//371 //kINAUNI
        public static int OTH_PP_50_KG_BAG_WEIGHT_IN_GRAM_2 { get; set; } //372
                                                                          // public static int OTH_SMART_WEIGHTMENT { get; set; } //373
        public static int OTH_ZERO_SUGAR_BAG_ALLOW { get { return SetData(374); } set { } } //374

        public static int OTH_AUDIT_LOG_IMPLEMENT { get; set; } //375
        public static int OTH_AUDIT_LOG_MINIMUM_KG { get; set; } //376

        public static int OTH_PRESSMUD_FREE_DAY { get; set; } //377

        public static int ANPRNUMBERAUTO { get; set; } //378
        public static int IGPCHECK { get; set; } //379

        public static int ChallanMIN_WT { get; set; }//380

        public static int AutoCaptureSecond { get; set; }//381

        public static int TRAFFIC_LIGHT_IMPLEMENT { get; set; }//382

        public static int OTHER_SENSOR_IMPLEMENT { get; set; }//383

        public static int OTHER_ANPR_ALLOW { get; set; }//384
        public static int SALES_GROSS_AI_IMPLEMENT { get; set; } //704
        public static int SALES_TARE_AI_IMPLEMENT { get; set; } //705
        //
        //

        //354=>  32
        //SUGAR WEIGHT ABNORMAL IMPLEMENT
        #endregion

        #region PURCHY IMPORT
        public static int IMP_GROWER_OR_FATHER_NAME_MISMATCH { get; set; } //401
        public static int IMP_GROWER_LOCK_THEN_GROWER_UNLOCK { get; set; } //402
        public static int IMP_CENTER_CODE_MISMATCH_UPDATE { get; set; } //403
        public static int IMP_MODE_UPDATE { get; set; } //404
        public static int IMP_DELETE_LOG { get; set; } //405
        public static int GROWER_NAME_OR_FATHER_NAME { get; set; } //406

        public static int IMP_FREEPURCHY { get; set; } //407
        public static int IMP_FREEPURCHY_MODE { get; set; } //407


        #endregion

        #region Set Data
        public static int SetData(int ParaID)
        {
            string Query = "";
            int Value = 0;
            Int64 LValue = 0;
            if (ParaID < 1)
            {
                #region SystemInfo
                MACAddress = SystemInfo.GetMACAddress();
                LocalIPAddress = SystemInfo.GetLocalIPAddress();
                InternetIP = SystemInfo.GetComputer_InternetIP();
                HostName = SystemInfo.GetHostName();
                CPUID = SystemInfo.GetCPUID();
                HDID = SystemInfo.HDID();
                #endregion

                #region Kanta
                if (File.Exists("vib.txt"))
                {
                    //    MessageBox.Show("SETTING FILE NOT FOUND !");
                    //    Application.Exit();
                    //    return 0;
                    //}
                    int _KID;
                    StreamReader sr = new StreamReader("vib.txt");
                    string Data = sr.ReadToEnd();
                    sr.Close();
                    //if (Data.Trim().Length == 0)
                    //{
                    //    MessageBox.Show("SETTING DATA NOT FOUND !");
                    //    Application.Exit();
                    //    return 0;
                    //}
                    //string CounterNo = Data.Trim();
                    int.TryParse(Data, out _KID);
                    Query = @"select K_ID,
  K_KANTA_NAME,
  K_IP,
  K_COMPUTERID,
  K_CAMERAI_IP,
  K_CAMERAI_USER,
  K_CAMERAI_PASS,
  K_CAMERAII_IP,
  K_CAMERAII_USER,
  K_CAMERAII_PASS,
  K_CAMERA_MODE,
  K_WEIGHTPORTNAME,
  K_BUTTONPORTNAME,
  K_LPTPURCHASE,
  K_LPTCENTRE,
  K_PTOKEN,
  K_PGROSS,
  K_PTARE,
  K_PEXITCOUNTER,
  K_CTOKEN,
  K_CGROSS,
  K_CTARE,
  K_CEXITCOUNTER,
  K_BAUDRATE,
  K_DIGITIZERTYPE, K_SPLVILL,k_SEQ_FREE,K_VOICE,K_DIGITIZER_OFFLINE,
  K_TOKWB,K_XP,K_PROCEEDBTN,K_TRAFFICLIGHTPORT,K_TRAFFIC_lIGHT,K_GRAPHICS_PRINT,K_AI,K_AI_API_URL from kanta where k_id='" + _KID + "'";
                    DataRow drKanta = oracle.OracleDb.get_DataRow(Query, Constr.constr);
                    if (drKanta == null)
                    {
                        MessageBox.Show("COUNTER NO NOT FOUND IN MASTER !");
                        Application.Exit();
                        return 0;
                    }
                    KANTA_NAME = drKanta["K_COMPUTERID"].ToString();
                    if (KANTA_NAME.Trim().ToUpper() != HostName.Trim().ToUpper())
                    {
                        MessageBox.Show("CUMPUTER NAME NOT MATCH FROM SETTING !" + KANTA_NAME.Trim().ToUpper());
                        Application.Exit();
                        return 0;
                    }
                    KANTA_COUNTERNO = Convert.ToInt32(drKanta["K_ID"].ToString());
                    KANTA_IP = drKanta["K_IP"].ToString();
                    KANTA_COMPUTERNAME = drKanta["K_ID"].ToString();
                    KANTA_CAMERA_MODE = Convert.ToInt32(drKanta["K_CAMERA_MODE"].ToString());
                    KANTA_CameraI_User = drKanta["K_CameraI_User"].ToString();
                    KANTA_CameraI_Pass = drKanta["K_CameraI_Pass"].ToString();
                    KANTA_CameraI_IP = drKanta["K_CameraI_IP"].ToString();
                    KANTA_CameraII_User = drKanta["K_CameraII_User"].ToString();
                    KANTA_CameraII_Pass = drKanta["K_CameraII_Pass"].ToString();
                    KANTA_CameraII_IP = drKanta["K_CameraII_IP"].ToString();
                    KANTA_PTOKEN = Convert.ToInt32(drKanta["K_PTOKEN"].ToString());
                    KANTA_PGROSS = Convert.ToInt32(drKanta["K_PGROSS"].ToString());
                    KANTA_PTARE = Convert.ToInt32(drKanta["K_PTARE"].ToString());
                    KANTA_PEXITCOUNTER = Convert.ToInt32(drKanta["K_PEXITCOUNTER"].ToString());
                    KANTA_CTOKEN = Convert.ToInt32(drKanta["K_CTOKEN"].ToString());
                    KANTA_CGROSS = Convert.ToInt32(drKanta["K_CGROSS"].ToString());
                    KANTA_CTARE = Convert.ToInt32(drKanta["K_CTARE"].ToString());
                    KANTA_CEXITCOUNTER = Convert.ToInt32(drKanta["K_CEXITCOUNTER"].ToString());
                    KANTA_WEIGHTPORTNAME = drKanta["K_WEIGHTPORTNAME"].ToString();
                    KANTA_BUTTONPORTNAME = drKanta["K_BUTTONPORTNAME"].ToString();
                    KANTA_LPTPURCHASE = drKanta["K_LPTPURCHASE"].ToString();
                    KANTA_LPTCENTRE = drKanta["K_LPTCENTRE"].ToString();
                    KANTA_BAUDRATE = Convert.ToInt32(drKanta["K_BAUDRATE"].ToString());
                    KANTA_DIGITIZERTYPE = Convert.ToInt32(drKanta["K_DIGITIZERTYPE"].ToString());
                    KANTA_TOKWB = Convert.ToInt32(drKanta["K_TOKWB"].ToString());
                    KANTA_SPECIAL_VILL_ALLOW = Convert.ToInt32(drKanta["K_SPLVILL"].ToString());
                    KANTA_SEQ_FREE = Convert.ToInt32(drKanta["k_SEQ_FREE"].ToString());
                    KANTA_VOICE = Convert.ToInt32(drKanta["K_VOICE"].ToString());
                    KANTA_DIGITIZER_OFFLINE = Convert.ToInt32(drKanta["K_DIGITIZER_OFFLINE"].ToString());
                    KANTA_XP_SYSTEM = Convert.ToInt32(drKanta["K_XP"].ToString());
                    KANTA_PROCEED_BTN = Convert.ToInt32(drKanta["K_PROCEEDBTN"].ToString());
                    KANTA_TRAFFICLIGHT_PORT = drKanta["K_TRAFFICLIGHTPORT"].ToString();
                    KANTA_TRAFFIC_LIGHT_IMPLEMENT = Convert.ToInt32(drKanta["K_TRAFFIC_lIGHT"].ToString());
                    KANTA_GRAPHICS_PRINT = Convert.ToInt32(drKanta["K_GRAPHICS_PRINT"].ToString());
                    KANTA_AI = Convert.ToInt32(string.IsNullOrEmpty(drKanta["K_AI"].ToString()) ? "0" : drKanta["K_AI"].ToString());
                    KANTA_AI_API_URL = drKanta["K_AI_API_URL"].ToString();

                }
                #endregion

                #region Season
                Query = @"Select S_ShiftHour,S_CheDateTime,S_IMGPATH,S_URLID,S_URLPass,
 UP_SMP_EARLY_RATE,
 UP_SMP_GENERAL_RATE,
 UP_SMP_REJECTED_RATE ,
 UP_TOT_EARLY_RATE ,
 UP_TOT_GENERAL_RATE ,
 UP_TOT_REJECTED_RATE,
 BIHAR_SMP_EARLY_RATE ,
 BIHAR_SMP_GENERAL_RATE ,
 BIHAR_SMP_REJECTED_RATE ,
 BIHAR_TOT_EARLY_RATE ,
 BIHAR_TOT_GENERAL_RATE ,
 BIHAR_TOT_REJECTED_RATE,
S_SEASONSTARTDATE,
S_SEASON,
S_FONTFAMILY,
S_FONTSIZE,
JOONA_PERCENT,
UNITNAME,SAP_URL,SAP_Authorization
from Season";
                DataRow dr = oracle.OracleDb.get_DataRow(Query, Constr.constr);
                if (dr != null)
                {
                    string ad = DateTime.Parse(dr["S_CheDateTime"].ToString()).ToString("HH").ToString();
                    ShiftStartTime = Convert.ToInt32(ad);
                    string S_ShiftHour = dr["S_ShiftHour"].ToString();
                    ShiftHour = Convert.ToInt32(S_ShiftHour);
                    CheDateTime = DateTime.Parse(dr["S_CheDateTime"].ToString()).TimeOfDay;
                    FTPIP = dr["S_IMGPATH"].ToString();
                    FTPUSER = dr["S_URLID"].ToString();
                    SEASON = dr["S_SEASON"].ToString();
                    FTPPASSWORD = dr["S_URLPass"].ToString();
                    UP_SMP_EARLY_RATE = Convert.ToDouble(dr["UP_SMP_EARLY_RATE"].ToString());
                    UP_SMP_GENERAL_RATE = Convert.ToDouble(dr["UP_SMP_GENERAL_RATE"].ToString());
                    UP_SMP_REJECTED_RATE = Convert.ToDouble(dr["UP_SMP_REJECTED_RATE"].ToString());
                    UP_TOT_EARLY_RATE = Convert.ToDouble(dr["UP_TOT_EARLY_RATE"].ToString());
                    UP_TOT_GENERAL_RATE = Convert.ToDouble(dr["UP_TOT_GENERAL_RATE"].ToString());
                    UP_TOT_REJECTED_RATE = Convert.ToDouble(dr["UP_TOT_REJECTED_RATE"].ToString());
                    BIHAR_SMP_EARLY_RATE = Convert.ToDouble(dr["BIHAR_SMP_EARLY_RATE"].ToString());
                    BIHAR_SMP_GENERAL_RATE = Convert.ToDouble(dr["BIHAR_SMP_GENERAL_RATE"].ToString());
                    BIHAR_SMP_REJECTED_RATE = Convert.ToDouble(dr["BIHAR_SMP_REJECTED_RATE"].ToString());
                    BIHAR_TOT_EARLY_RATE = Convert.ToDouble(dr["BIHAR_TOT_EARLY_RATE"].ToString());
                    BIHAR_TOT_GENERAL_RATE = Convert.ToDouble(dr["BIHAR_TOT_GENERAL_RATE"].ToString());
                    BIHAR_TOT_REJECTED_RATE = Convert.ToDouble(dr["BIHAR_TOT_REJECTED_RATE"].ToString());
                    JOONA_PERCENT = Convert.ToDecimal(dr["JOONA_PERCENT"].ToString());
                    SAP_URL = dr["SAP_URL"].ToString();
                    SAP_Authorization = dr["SAP_Authorization"].ToString();
                    //UNIT_NAME = dr["UNITNAME"].ToString();
                    FONTFAMILY = dr["S_FONTFAMILY"].ToString();
                    FONTSIZE = Convert.ToInt32(dr["S_FONTSIZE"].ToString());
                    UNIT_NAME = " ";
                }
                #endregion
                Query = "SELECT CON_ID,CON_VALUE FROM WEIGHT_PARAM ORDER BY CON_ID";
                if (ConfigurationManager.AppSettings["URLFRONT"] == null)
                {
                    MessageBox.Show("URLFRONT APPSETTINGS NOT FOUND");
                    Application.Exit();
                    return 0;
                }
                if (ConfigurationManager.AppSettings["URLBACK"] == null)
                {
                    MessageBox.Show("URLBACK APPSETTINGS NOT FOUND");
                    Application.Exit();
                    return 0;
                }
                VLCFRONT = ConfigurationManager.AppSettings["URLFRONT"].ToString();
                VLCBACK = ConfigurationManager.AppSettings["URLBACK"].ToString();
                IMAGE_FOLDER_PATH = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                setParameterLimit();
            }
            else
            {
                Query = "SELECT CON_ID,CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=" + ParaID;

            }
            DataTable DT = oracle.OracleDb.get_Table(Query, Constr.constr);
            if (DT != null && DT.Rows.Count > 0)
            {
                foreach (DataRow item in DT.Rows)
                {
                    Int64 TempValues = 0;
                    int Code = Convert.ToInt32(item["CON_ID"].ToString());
                    if (Code == 33)
                    {
                        LValue = Convert.ToInt64(item["CON_VALUE"].ToString());
                        TempValues = LValue;
                    }
                    else
                    {
                        Value = Convert.ToInt32(item["CON_VALUE"].ToString());
                        TempValues = Value;
                    }
                    Int64 MinValue = 0, MaxValue = 0;
                    if (!CheckValidate(Code, TempValues, out MinValue, out MaxValue))
                    {
                        MessageBox.Show("PARAMETER ID=>" + Code + " VALUE IS=>" + TempValues + " IT SHOULD BE BETWEEN " + MinValue + " TO " + MaxValue);
                    }
                    switch (Code)
                    {
                        #region Purchase Token
                        case 1: KACHA_TOKEN_IMPLEMENT = Value; break;
                        case 2: KACHA_TOKEN_SEQUANCE = Value; break;
                        case 3: KACHA_TOKEN_JUMP = Value; break;
                        case 4: Allowed_KACHA_TokenNumber = Value; break;
                        case 5: FACTORY_VEHCLE_NO_IMPLEMENT = Value; break;
                        case 6: UPDATE_PLANT_TYPE_BY_USER = Value; break;
                        case 7: UPDATE_VARIETY_GROUP_BY_USER = Value; break;
                        case 8: MILL_GATE_CODE = Value; break;
                        case 9: BAD_CANE_LIMIT_IMPLEMENT = Value; break;
                        case 10: BAD_CANE_MAXIMUM_LIMIT = Value; break;
                        case 11: TRACTOR_MAKE_IMPLEMENT = Value; break;
                        case 12: PURCHY_VALID_DAYS = Value; break;
                        case 13: PURCHY_ADVANCE_DAYS = Value; break;
                        case 14: ALLOW_PRINT_TOKEN = Value; break;
                        case 15: CANE_BRINGING_DATE_CHECK = Value; break;
                        case 16: SHIFT_TIMING_IMPLEMENT = Value; break;
                        case 17: SHIFT_TIMING_VARY_FROM = Value; break;
                        case 18: SHIFT_FREE_TIME_FROM = Value; break;
                        case 19: SHIFT_FREE_TIME_TILL = Value; break;
                        case 20: SHIFT_TIMING_VARY_TO = Value; break;
                        case 21: TOKEN_MODE_CHANGE = Value; break;
                        case 22: TOKEN_MODE_WEBRIDGE_GROUP = Value; break;
                        case 23: BINDING_FLAG_IMPLEMENT = Value; break;
                        case 24: DISPLAY_TOKEN_WEIGHT = Value; break;
                        case 25: VARIETY_CHECKER_IMPLEMENT = Value; break;
                        case 26: FREE_PURCHY_IMPLEMENT = Value; break;
                        case 27: FREE_PURCHY_SOC_AND_VILLAGE_SOC_CHECK = Value; break;
                        case 28: TRUCK_NO_REQUIRED = Value; break;
                        case 29: FACTORY_VEHCLE_MAX = Value; break;
                        case 30: FACTORY_VEHCLE_MIN_TIME_DIFF_TARE_TO_TOKEN = Value; break;
                        case 31: TRUCK_TROLLY_NO_IMPLEMENT = Value; break;
                        case 32: DRIVER_NAME_IMPLEMENT = Value; break;
                        // case 33: ALLOW_INDENNO_GATE_WEIGHTMENT = LValue; break;
                        case 34: BURNT_INDENNO_CHECK = Value; break;
                        case 35: FREE_PURCHY_CANE_BRINGING_DATE = Value; break;
                        case 36: FREE_PURCHY_MODE_UPDATE = Value; break;
                        case 37: PURCHY_VALID_DAYS_BIHAR = Value; break;
                        case 38: PURCHY_ADVANCE_DAYS_BIHAR = Value; break;
                        case 39: INDENT_EXPIRE_ALLOW_HOURS = Value; break;
                        #endregion

                        #region Purchase Gross
                        case 51: TOKEN_TO_GROSS_TIME_CHECK_IMPLEMENT = Value; break;
                        case 52: TOKEN_TO_GROSS_TIME_MINIMUM_MINUTS = Value; break;
                        case 53: TOKEN_TO_GROSS_TIME_MAXIMUM_MINUTS = Value; break;
                        case 54: BURNT_CANE_HADA_FREE = Value; break;
                        case 55: PURCHASE_TOKEN_TO_GROSS_SEQUANCE_IMPLEMENT = Value; break;
                        case 56: PURCHASE_TOKEN_TO_GROSS_JUMP_ALLOWED_CART = Value; break;
                        case 57: PURCHASE_TOKEN_TO_GROSS_JUMP_ALLOWED_TROLLEY = Value; break;
                        case 58: ALLOWED_TOKEN_NUMBER_TOKEN_TO_GROSS_SEQUANCE_CHECK = Value; break;
                        case 59: PURCHASE_GROSS_CONSECUTIVE_WEIGHT_CHECK_IMPLEMENT = Value; break;
                        case 60: PURCHASE_GROSS_CONSECUTIVE_WEIGHT_IN_KG = Value; break;
                        case 61: ALLOW_PURCHASE_GROSS_CONSECUTIVE_WEIGHT_TKENNO = Value; break;
                        case 62: PURCHASE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT = Value; break;
                        case 63: ALLOW_PURCHASE_TKENNO_FOR_GROSS_HADA_MIN_WEIGHT_CHECK = Value; break;
                        case 64: ALLOW_PURCHASE_TKENNO_FOR_GROSS_HADA_MAX_WEIGHT_CHECK = Value; break;
                        case 65: PURCHASE_MAXIMUM_CART_OR_TROLLEY_AT_DONGA_IMPLEMENT = Value; break;
                        case 66: PURCHASE_MAXIMUM_CART_AT_DONGA = Value; break;
                        case 67: PURCHASE_MAXIMUM_TROLLEY_AT_DONGA = Value; break;
                        case 68: ALLOW_PRINT_GROSS = Value; break;
                        case 69: GROSS_MODE_WEBRIDGE_VALIDATE = Value; break;
                        case 70: PURCHASE_TOKEN_TO_GROSS_JUMP_BACK_ALLOWED_CART = Value; break;
                        case 71: PURCHASE_TOKEN_TO_GROSS_JUMP_BACK_ALLOWED_TROLLEY = Value; break;
                        case 72: PURCHASE_TOKEN_TO_GROSS_JUMP_For_ALLOWED_TRACTORCART = Value; break;
                        case 73: PURCHASE_TOKEN_TO_GROSS_JUMP_BACK_ALLOWED_TRACTORCART = Value; break;
                        case 74: PURCHASE_MAXIMUM_TRACTORCART_AT_DONGA = Value; break;
                        case 75: PURCHASE_GROSS_EXIT_GATE_IMPLEMENT = Value; break;
                        case 76: PURCHASE_GROSS_EXIT_GATE_PRINT = Value; break;
                        case 77: PURCHASE_GROSS_TROLLEY_MAKE_UPDATE = Value; break;
                        case 78: PURCHASE_GROSS_TRAFFIC_LIGHT = Value; break;


                        #endregion

                        #region PURCHASE TARE
                        case 101: GROSS_TO_TARE_TIME_CHECK_IMPLEMENT = Value; break;
                        case 102: GROSS_TO_TARE_TIME_MINIMUM_MINUTS = Value; break;
                        case 103: GROSS_TO_TARE_TIME_MAXIMUM_MINUTS = Value; break;
                        case 104: PURCHASE_MAXIMUM_EXIT_COUNTER_TIME_MINUTE = Value; break;
                        case 105: PURCHASE_TARE_HADA_WEIGHT_CHECK_IMPLEMENT = Value; break;
                        case 106: ALLOW_PURCHASE_TKENNO_FOR_TARE_HADA_MIN_WEIGHT_CHECK = Value; break;
                        case 107: ALLOW_PURCHASE_TKENNO_FOR_TARE_HADA_MAX_WEIGHT_CHECK = Value; break;
                        case 108: PURCHASE_PRINT_ON_TARE = Value; break;
                        case 109: PURCHASE_EXIT_COUNTER_IMPLEMENT = Value; break;
                        case 110: ALLOW_PRINT_TARE_ON_EXIT = Value; break;
                        case 111: DONGA_STUMPING_CHECK_IMPLEMENT = Value; break;
                        case 112: TARE_MODE_WEBRIDGE_VALIDATE = Value; break;
                        case 113: ALLOW_PURCHASE_TKENNO_REPRINT = Value; break;
                        case 114: TARE_PRE_PRINTED_SLIP = Value; break;
                        case 115: MILL_NO_IMPLEMENT = Value; break;
                        case 116: MILL_NO_MAXIMUM = Value; break;
                        case 117: GROWER_TROLLEY_TARE_DIFF_CHECK_IMPLEMENT = Value; break;
                        case 118: GROWER_TROLLEY_TARE_DIFF_KG = Value; break;
                        case 119: PURCHSE_TARE_TRAFFIC_LIGHT = Value; break;
                        #endregion

                        #region CENTRE TOKEN
                        case 151: CENTRE_TOKEN_CENTRE_TRUCK_CARD_MODE = Value; break;
                        case 152: CENTRE_TOKEN_CHALLAN_VALID_DAYS = Value; break;
                        case 153: CENTRE_TOKEN_HHT_CHALLAN_IMPLIMENTED = Value; break;
                        case 154: CENTRE_TRUCK__MIN_TIME_DIFF_TARE_TO_TOKEN = Value; break;
                        case 155: CENTRE_TOKEN_ALLOW_TRUCK_MIN_TIME_DIFF_TARE_TO_TOKEN = Value; break;
                        case 156: CENTRE_TOKEN_KACHA_TOKEN_IMPLEMENT = Value; break;
                        case 157: CENTRE_TOKEN_KACHA_TOKEN_SEQUANCE_IMPLEMENT = Value; break;
                        case 158: CENTRE_TOKEN_KACHA_TOKEN_JUMP_ALLOWED = Value; break;
                        case 159: CENTRE_TOKEN_ALLOWED_KACHA_TOKEN_NUMBER = Value; break;
                        case 160: CENTRE_FACTORY_VEHCLE_NO_IMPLEMENT = Value; break;
                        case 161: ALLOW_PRINT_TTOKEN = Value; break;
                        case 162: CENTRE_TOKEN_MODE_WEBRIDGE_VALIDATE = Value; break;
                        case 163: CENTRE_TOKEN_ST_CHALLAN_VALIDATE = Value; break;
                        case 164: CENTRE_TOKEN_UPDATE_TRUCK_NO = Value; break;
                        case 165: CENTRE_TOKEN_UPDATE_CENTRE_CLERK = Value; break;
                        case 166: CENTRE_TOKEN_UPDATE_TARNSPOTER = Value; break;
                        case 167: CENTRE_TOKEN_UPDATE_LOADER = Value; break;
                        case 168: CENTRE_TOKEN_UPDATE_DISPACH_DATE = Value; break;
                        case 169: CENTRE_TOKEN_UPDATE_DISPACHTIME = Value; break;
                        case 170: CENTRE_TOKEN_UPDATE_ARRIVAL_DATE = Value; break;
                        case 171: CENTRE_TOKEN_UPDATE_ARRIVAL_TTIME = Value; break;
                        case 172: CENTRE_TOKEN_UPDATE_NILL_TRIP = Value; break;
                        case 173: CENTRE_TOKEN_UPDATE_PROT_NILL = Value; break;
                        case 174: CENTRE_TOKEN_UPDATE_CENTRE_BAL = Value; break;
                        case 175: CENTRE_TOKEN_BINDING_FLAG_IMPLEMENT = Value; break;
                        case 176: CENTRE_TOKEN_UPDATE_DRIVER_NAME = Value; break;
                        #endregion

                        #region CENTRE GROSS
                        case 201: CENTRE_TOKEN_TO_GROSS_TIME_CHECK_IMPLEMENT = Value; break;
                        case 202: CENTRE_TOKEN_TO_GROSS_TIME__MINIMUM_MINUTS = Value; break;
                        case 203: CENTRE_TOKEN_TO_GROSS_TIME__MAXIMUM_MINUTS = Value; break;
                        case 204: CENTRE_ALLOWED_TOKEN_NUMBER_TOKEN_TO_GROSS_TIME_CHECK = Value; break;
                        case 205: CENTRE_TOKEN_TO_GROSS_SEQUANCE_IMPLEMENT = Value; break;
                        case 206: CENTRE_TOKEN_TO_GROSS_TRUCK_JUMP_ALLOWED = Value; break;
                        case 207: CENTRE_ALLOWED_TOKEN_NUMBER_TOKEN_TO_GROSS_SEQUANCE_CHECK = Value; break;
                        case 208: CENTRE_GROSS_CONSECUTIVE_WEIGHT_CHECK_IMPLEMENT = Value; break;
                        case 209: CENTRE_GROSS_CONSECUTIVE_WEIGHT_IN_KG = Value; break;
                        case 210: CENTRE_ALLOW_GROSS_CONSECUTIVE_WEIGHT_TKENNO = Value; break;
                        case 211: CENTRE_GROSS_HADA_WEIGHT_CHECK_IMPLEMENT = Value; break;
                        case 212: CENTRE_ALLOW__TOKEN_FOR_GROSS_HADA_MIN_WEIGHT_CHECK = Value; break;
                        case 213: CENTRE_ALLOW_TKENNO_FOR_GROSS_HADA_MAX_WEIGHT_CHECK = Value; break;
                        case 214: CENTRE_MAXIMUM_TRUCK_AT_DONGA_IMPLEMENT = Value; break;
                        case 215: CENTRE_MAXIMUM_TRUCK_AT_DONGA = Value; break;
                        case 216: ALLOW_PRINT_TGROSS = Value; break;
                        case 217: CENTRE_GROSS_MODE_WEBRIDGE_VALIDATE = Value; break;
                        case 218: CENTRE_TOKEN_TO_GROSS_TRUCK_BACK_JUMP_ALLOWED = Value; break;
                        case 219: CENTRE_TOKEN_TO_GROSS_TRALA_FORNT_JUMP_ALLOWED = Value; break;
                        case 220: CENTRE_TOKEN_TO_GROSS_TRALA_BACK_JUMP_ALLOWED = Value; break;
                        case 221: CENTRE_MAXIMUM_TRALA_AT_DONGA = Value; break;
                        case 222: CENTRE_GROSS_TRAFFIC_LIGHT = Value; break;


                        #endregion

                        #region CENTRE TARE
                        case 251: CENTRE_GROSS_TO_TARE_TIME_CHECK_IMPLEMENT = Value; break;
                        case 252: CENTRE_GROSS_TO_TARE_TIME_MINIMUM_MINUTS = Value; break;
                        case 253: CENTRE_GROSS_TO_TARE_TIME_MAXIMUM_MINUTS = Value; break;
                        case 254: CENTRE_WEIGHT_NOT_SHOW_ON_EXIT_COUNTER = Value; break;
                        case 255: CENTRE_TARE_HADA_WEIGHT_CHECK_IMPLEMENT = Value; break;
                        case 256: CENTRE_MAXIMUM_EXIT_COUNTER_TIME_MINUTE = Value; break;
                        case 257: CENTRE_ALLOW_TKENNO_FOR_TARE_HADA_MAX_WEIGHT_CHECK = Value; break;
                        case 258: CENTRE_PRINT_ON_TARE = Value; break;
                        case 259: CENTRE_EXIT_COUNTER_IMPLEMENT = Value; break;
                        case 260: CENTRE_STANDARD_TARE_WEIGHT_IMPLEMENT = Value; break;
                        case 261: CENTRE_STANDARD_TARE_WEIGHT_IN_KG = Value; break;
                        case 262: CENTRE_ALLOW_STANDARD_TARE_WEIGHT_CHECK_TOKEN_NO = Value; break;
                        case 263: ALLOW_PRINT_TTARE_ON_EXIT = Value; break;
                        case 264: CENTRE_TARE_MODE_WEBRIDGE_VALIDATE = Value; break;
                        case 265: ALLOW_CENTRE_TKENNO_REPRINT = Value; break;
                        case 266: CENTRE_TARE_UNLOAD_MST = Value; break;
                        case 267: CENTRE_TARE_TRAFFIC_LIGHT = Value; break;
                        #endregion

                        #region Comman Parameter
                        case 501: IMAGE_COMPRESS_PERCENT = Value; break;
                        case 502: CHECK_IMAGE_TRANSFER_BEFORE_SAVE_TRAN = Value; break;
                        case 503: AUDIT_LOG_IMPLEMENT = Value; break;
                        case 504: AUDIT_MINIMUM_WEIGHT_IN_KG = Value; break;
                        case 505: MANUAL_WEIGHTMENT = Value; break;
                        case 506: DBQUERY_LOG = Value; break;
                        case 507: DIGITIZER_ONLINE = Value; break;
                        case 508: SMART_MIN_WEIGHT = Value; break;
                        case 509: MANUAL_WEIGHT_SPEAK = Value; break;
                        case 510: ABNORMAL_RIGHTS_IMPLEMENT = Value; break;
                        case 511: ABNORMAL_APP_BY_RIGHTS_IMPLEMENT = Value; break;
                        case 512: APP_BY_2_IMPLEMENT = Value; break;
                        case 513: FACTORY_CODE = Value; break;
                        case 514: UGC_IMPLEMENT = Value; break;
                        case 515: UGC_DSPLAY = Value; break;
                        case 516: F10_ACTIVE = Value; break;
                        case 517: WRITE_WEIGHT_ON_IMAGE_IMPLEMENT = Value; break;
                        case 518: ABNORMAL_CANEINCHARGE_RIGHTS_IMPLEMENT = Value; break;
                        case 519: ABNORMAL_CANEGM_RIGHTS_IMPLEMENT = Value; break;
                        //
                        //ABNORMAL_APP_BY_RIGHTS_IMPLEMENT
                        #endregion

                        #region PressMud
                        case 301: TOTAL_BOOKING_LIMIT_FOR_A_SEASON = Value; break;
                        case 302: TOTAL_BOOKING_LIMIT_IN_QTLS_FOR_A_DATE = Value; break;
                        case 303: MAX_QTY_OF_BASIC_QUOTA_PERCENT = Value; break;
                        case 304: MIN_BASIC_QUOTA_ENTITLE = Value; break;
                        case 305: MINIMUM_BOOKED_QTY = Value; break;
                        case 306: MAXIMUM_BOOKED_QTY = Value; break;
                        case 307: ADVANCE_DAYS_FOR_BOOKING = Value; break;
                        case 308: DAY_OFF_1_TO_7_SUNDAY_TO_SATURDAY = Value; break;
                        case 309: BOOKING_TIME_START = Value; break;
                        case 310: BOOKING_TIME_END = Value; break;
                        case 311: PRESSMUD_LEFT_QUANTITY = Value; break;
                        case 312: PRESSMUD_FOC_Allow = Value; break;
                        case 313: PRESSMUD_MAX_FOC_TOKEN_PER_GROWER = Value; break;

                        #endregion

                        #region Other Weightment
                        case 351: OTH_TRUCK_STANDARD_TARE_WEIGHT_IN_KG = Value; break;
                        case 352: OTH_PP_50_KG_BAG_WEIGHT_IN_GRAM = Value; break;
                        case 353: OTH_PP_100_KG_BAG_WEIGHT_IN_GRAM = Value; break;
                        case 354: OTH_ALLOW_SUGAR_WEIGHT_DIFF_IN_KG = Value; break;
                        case 355: OTH_DISPLAY_SUGAR_BAG_WEIGHT = Value; break;
                        case 356: OTH_PARTY_MASTER_IMPLEMENT = Value; break;
                        case 357: OTH_MAX_TIME_GAP_BETWEEN_TOKEN_TO_FIRST_WEIGHT_IN_MINUTES = Value; break;
                        case 358: OTH_MAX_TIME_GAP_BETWEEN_FIRST_TO_SECOND_WEIGHT_IN_MINUTES = Value; break;
                        case 359: OTH_TOKEN_IMPLEMENT = Value; break;
                        case 360: OTH_TOKEN_PRINT_IMPLEMENT = Value; break;
                        case 361: OTH_DIRECT_PRINT_ON_TOKEN_IMPLEMENT = Value; break;
                        case 362: OTH_DIRECT_PRINT_ON__WEIGHT_IMPLEMENT = Value; break;
                        case 363: OTH_MANUAL_TOKEN_IMPLETEMENT = Value; break;
                        case 364: OTH_DOUBLE_STEP_VALIDATION_IMPLEMENT = Value; break;
                        case 365: OTH_ASK_FOR_REPRINT_ON_TOKEN = Value; break;
                        case 366: OTH_ASK_FOR_REPRINT_ON_WEIGHT = Value; break;
                        case 367: OTH_CRUSHING_DATE_IMPLEMENT = Value; break;
                        case 368: OTH_WEIGHT_PRINT_MODE = Value; break;
                        case 369: OTH_SUGAR_WEIGHT_ABNORMAL_IMPLEMENT = Value; break;
                        case 370: OTH_ABNORMAL_RIGHTS_IMPLEMENT = Value; break;
                        case 371: OTH_ALLOW_SUGAR_WEIGHT_DIFF_IN_KG_2 = Value; break;
                        case 372: OTH_PP_50_KG_BAG_WEIGHT_IN_GRAM_2 = Value; break;
                        // case 373: OTH_SMART_WEIGHTMENT = Value;break;
                        case 374: OTH_ZERO_SUGAR_BAG_ALLOW = Value; break;
                        case 375: OTH_AUDIT_LOG_IMPLEMENT = Value; break;
                        case 376: OTH_AUDIT_LOG_MINIMUM_KG = Value; break;
                        case 377: OTH_PRESSMUD_FREE_DAY = Value; break;
                        case 378: ANPRNUMBERAUTO = Value; break;
                        case 379: IGPCHECK = Value; break;
                        case 380: ChallanMIN_WT = Value; break;
                        case 381: AutoCaptureSecond = Value; break;
                        case 382: TRAFFIC_LIGHT_IMPLEMENT = Value; break;
                        case 383: OTHER_SENSOR_IMPLEMENT = Value; break;
                        case 384: OTHER_ANPR_ALLOW = Value; break;
                        case 704: SALES_GROSS_AI_IMPLEMENT = Value; break;
                        case 705: SALES_TARE_AI_IMPLEMENT = Value; break;
                        #endregion

                        #region PURCHY IMPORT
                        case 401: IMP_GROWER_OR_FATHER_NAME_MISMATCH = Value; break;
                        case 402: IMP_GROWER_LOCK_THEN_GROWER_UNLOCK = Value; break;
                        case 403: IMP_CENTER_CODE_MISMATCH_UPDATE = Value; break;
                        case 404: IMP_MODE_UPDATE = Value; break;
                        case 405: IMP_DELETE_LOG = Value; break;
                        case 406: GROWER_NAME_OR_FATHER_NAME = Value; break;
                        case 407: IMP_FREEPURCHY = Value; break;
                        case 408: IMP_FREEPURCHY_MODE = Value; break;
                        #endregion

                        default: break;
                    }
                }
            }
            if (ParaID < 1)
            {
                string MANUALWEIGHTMENT = "";
                if (ConfigurationManager.AppSettings["MANUALWEIGHTMENT"] == null)
                {
                    MessageBox.Show("MANUALWEIGHTMENT APPSETTINGS NOT FOUND");
                    Application.Exit();
                    return 0;
                }
                else
                {
                    MANUALWEIGHTMENT = ConfigurationManager.AppSettings["MANUALWEIGHTMENT"].ToString();
                }
                int IsManual;
                int.TryParse(MANUALWEIGHTMENT, out IsManual);
                if (MANUAL_WEIGHTMENT != IsManual)
                {
                    MessageBox.Show("MANUAL WEIGHTMENT FLAG MISMATCH");
                    Application.Exit();
                    return 0;
                }
                if (FACTORY_CODE == 50 || FACTORY_CODE == 51 || FACTORY_CODE == 52)
                {
                    SubDelMode = 1;
                }
                else
                {
                    SubDelMode = 0;
                }

            }
            return Value;
        }


        public static bool CheckValidate(int Code, Int64 TempValues, out Int64 Min, out Int64 Max)
        {
            bool isValid = true;
            Min = 0; Max = 0;
            if (objList != null && objList.Count > 0)
            {
                ParameterLimit pl = objList.Where(c => c.PID == Code).FirstOrDefault();
                if (pl != null && (TempValues < pl.MinValue || TempValues > pl.MaxValue))
                {
                    Min = pl.MinValue; Max = pl.MaxValue;
                    return false;
                }
            }
            return isValid;
        }


        #endregion

        #region Used Method
        public static string getUHFWT()
        {
            OtherWeightment_BL objBL = new OtherWeightment_BL();
            if (UHFNO1 != null && UHFNO1.Length > 0)
            {
                int pos = 0;
                while (UHFNO1.Length - pos >= 26)
                {
                    string part = UHFNO1.Substring(pos, 26);
                    string CNo = objBL.checkTokenvalid(part);
                    if (!string.IsNullOrEmpty(CNo))
                    {
                        return part;
                    }
                    pos += 26;
                }
            }
            if (UHFNO2 != null && UHFNO2.Length > 0)
            {
                int pos = 0;
                while (UHFNO2.Length - pos >= 26)
                {
                    string part = UHFNO2.Substring(pos, 26);
                    string CNo = objBL.checkTokenvalid(part);
                    if (!string.IsNullOrEmpty(CNo))
                    {
                        return part;
                    }
                    pos += 26;
                }                
            }
            if (UHFNO1 != null && UHFNO1.Length > 0)
            {
                return UHFNO1;
            }
            if (UHFNO2 != null && UHFNO2.Length > 0)
            {
                return UHFNO2;
            }
            return "";
        }
        public static string getUHF1()
        {
            if (UHFNO1 != null && UHFNO1.Length > 0)
            {
                return UHFNO1;
            }
            return "";
        }
        public static string getUHF2()
        {
            OtherWeightment_BL objBL = new OtherWeightment_BL();
            if (UHFNO2 != null && UHFNO2.Length > 0)
            {
                int pos = 0;
                while (UHFNO2.Length - pos >= 26)
                {
                    string part = UHFNO2.Substring(pos, 26);
                    string CNo = objBL.checkTokenvalidForExit(part);
                    if (!string.IsNullOrEmpty(CNo))
                    {
                        return part;
                    }
                    pos += 26;
                }
            }
            return "";

        }



        public static char GetShift(DateTime CDate)
        {
            string tim = CDate.ToString("HH");
            if (GWControl.FACTORY_CODE == 50)// GOLA SHIFT CONDITION
            {
                return GetShiftGola(Convert.ToInt32(tim));
            }
            int c = Convert.ToInt32(tim) - ShiftStartTime;
            int a = Convert.ToInt32(c) / ShiftHour;
            if (c < 0)
            {
                return 'C';
            }
            else if (a < 1)
            {
                return 'A';
            }
            else if (a < 2)
            {
                return 'B';
            }
            else if (a < 3)
            {
                return 'C';
            }
            else
            {
                return 'A';
            }
        }

        public static char GetShiftGola(int Time)
        {
            if (Time == 6 || Time == 7 || Time == 8 || Time == 9 || Time == 10 || Time == 11 || Time == 12 || Time == 13 || Time == 14 || Time == 15 || Time == 16 || Time == 17)
            {
                return 'A';
            }
            else if (Time == 18 || Time == 19 || Time == 20 || Time == 21 || Time == 22 || Time == 23 || Time == 0 || Time == 1)
            {
                return 'B';
            }
            else if (Time == 2 || Time == 3 || Time == 4 || Time == 5)
            {
                return 'C';
            }
            else
            {
                return 'C';
            }
        }

        public static DateTime GetCrussDate()
        {
            DateTime Dt = new DateTime();
            DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
            if (CDate.TimeOfDay >= GWControl.CheDateTime)
            {
                Dt = CDate;
            }
            else
            {
                CDate = CDate.AddDays(-1);
                Dt = CDate;
            }
            return Dt;
        }

        public static int GetModeData(string ModeCode, int ValueMode)
        {
            int ReturnValue = 0;
            string _TabName = "VIB_MODES";
            if (SubDelMode == 1)
            {
                _TabName = "VIB_SUBMODES";
            }
            string Query = "select ";
            switch (ValueMode)
            {
                case 1:
                    Query = Query + " ISNULL(MD_MIN_GR,0) ";
                    break;
                case 2:
                    Query = Query + " ISNULL(MD_MAX_GROSS,0) ";
                    break;
                case 3:
                    Query = Query + "ISNULL(MD_MIN_TARE,0) ";
                    break;
                case 4:
                    Query = Query + " ISNULL(MD_MAX_TARE_LIMIT,0) ";
                    break;
                case 5:
                    Query = Query + " ISNULL(MD_MIN_NT,0) ";
                    break;
                case 6:
                    Query = Query + " ISNULL(MD_MAX_TO_MAX_GROSS,0) ";
                    break;
                case 7:
                    Query = Query + " ISNULL(MD_MAX_NT,0) ";
                    break;
            }
            Query = Query + " from " + _TabName + " where md_code=" + ModeCode;


            string Data = oracle.OracleDb.get_String(Query, Constr.constr);
            int.TryParse(Data, out ReturnValue);

            return ReturnValue;
        }
        public static int GetLastGrossTokenNoCart()
        {
            int ReturnValue = 0;
            string Query = "select ISNULL(CN_LTG_C,0) from season";
            string Data = oracle.OracleDb.get_String(Query, Constr.constr);
            int.TryParse(Data, out ReturnValue);
            return ReturnValue;
        }
        public static int GetLastGrossTokenNoTrolley()
        {
            int ReturnValue = 0;
            string Query = "select ISNULL(CN_LTG_T,0) from season";
            string Data = oracle.OracleDb.get_String(Query, Constr.constr);
            int.TryParse(Data, out ReturnValue);
            return ReturnValue;
        }

        public static int GetLastGrossTokenNoTRACTORCART()
        {
            int ReturnValue = 0;
            string Query = "select ISNULL(CN_LTG_TC,0) from season";
            string Data = oracle.OracleDb.get_String(Query, Constr.constr);
            int.TryParse(Data, out ReturnValue);
            return ReturnValue;
        }

        public static int GetLastGrossTokenNoTRUCK()
        {
            int ReturnValue = 0;
            string Query = "select ISNULL(CN_LTG_TRUCK,0) from season";
            string Data = oracle.OracleDb.get_String(Query, Constr.constr);
            int.TryParse(Data, out ReturnValue);
            return ReturnValue;
        }
        public static int GetLastGrossTokenNoTRALA()
        {
            int ReturnValue = 0;
            string Query = "select ISNULL(CN_LTG_TRALA,0) from season";
            string Data = oracle.OracleDb.get_String(Query, Constr.constr);
            int.TryParse(Data, out ReturnValue);
            return ReturnValue;
        }
        public static bool CheckPURCHASE_MAXIMUM_CART_OR_TROLLEY_AT_DONGA(string TokenNo, string ModeGroup)
        {
            int CTCount = 0;
            bool Result = false;

            if (GWControl.PURCHASE_MAXIMUM_CART_OR_TROLLEY_AT_DONGA_IMPLEMENT == 1)
            {
                string Query = "select count(*) from VIB_gross where gr_mode in(select md_code from VIB_modes where md_group = " + ModeGroup + ")";
                string d = oracle.OracleDb.get_String(Query, Constr.constr);
                int.TryParse(d, out CTCount);
                if (ModeGroup == "1")
                {
                    if (CTCount < PURCHASE_MAXIMUM_CART_AT_DONGA)
                    {
                        Result = true;
                    }
                }
                else if (ModeGroup == "2")
                {
                    if (CTCount < PURCHASE_MAXIMUM_TROLLEY_AT_DONGA)
                    {
                        Result = true;
                    }
                }
                else if (ModeGroup == "3")
                {
                    if (CTCount < PURCHASE_MAXIMUM_TRACTORCART_AT_DONGA)
                    {
                        Result = true;
                    }
                }
            }
            else if (GWControl.PURCHASE_MAXIMUM_CART_OR_TROLLEY_AT_DONGA_IMPLEMENT == 2)
            {
                string Query = "select count(*) from VIB_gross where GR_WB_NO='" + GWControl.KANTA_COUNTERNO + "' and gr_mode in(select md_code from VIB_modes where md_group = " + ModeGroup + ")";
                string d = oracle.OracleDb.get_String(Query, Constr.constr);
                int.TryParse(d, out CTCount);
                int Limit;
                Query = "select ISNULL(VY_MAX_COUNT,0) from VALIDATE_INYARD where VY_WB_NO='" + GWControl.KANTA_COUNTERNO + "' and VY_MODE_GROUP='" + ModeGroup + "'";
                d = oracle.OracleDb.get_String(Query, Constr.constr);
                int.TryParse(d, out Limit);
                if (CTCount < Limit)
                {
                    Result = true;
                }
            }
            return Result;
        }
        public static bool CheckCENTRE_MAXIMUM_TRUCK_AT_DONGA(string ModeGroup)
        {
            int CTCount = 0;
            bool Result = false;
            string Query = "select count(*) from VIB_TRUCKDAT where ISNULL(t_tare, 0) = 0 AND T_MODE IN(SELECT CMD_MODECODE FROM CENTRE_MODES_MAP WHERE CMD_MODECATEG='" + ModeGroup + "')";
            string d = oracle.OracleDb.get_String(Query, Constr.constr);
            int.TryParse(d, out CTCount);
            if (ModeGroup == "1")
            {
                if (CTCount < CENTRE_MAXIMUM_TRUCK_AT_DONGA)
                {
                    Result = true;
                }
            }
            else if (ModeGroup == "2")
            {
                if (CTCount < CENTRE_MAXIMUM_TRALA_AT_DONGA)
                {
                    Result = true;
                }
            }
            return Result;
        }
        public static DataTable getModeGroup()
        {
            string Query = "SELECT * FROM MODEGROUP ORDER BY MODECODE";
            return OracleDb.get_Table(Query, Constr.constr);
        }
        public static bool CheckAbnormal(string AW_type, string aw_doc_no, string AwWb, string aw_reason)
        {
            int CTCount;
            //23/03/2021 
            // string Query = "select count(*) from ABNORMAL_WMNT where AW_type='" + AW_type + "' and aw_doc_no='" + aw_doc_no + "' and CAST(aw_date AS DATE)=CAST(getdate() AS DATE ) and aw_wb_no='" + AwWb + "' and aw_reason='" + aw_reason + "'";
            string Query = "select count(*) from ABNORMAL_WMNT where AW_type='" + AW_type + "' and aw_doc_no='" + aw_doc_no + "' and  aw_reason='" + aw_reason + "'";
            string d = oracle.OracleDb.get_String(Query, Constr.constr);
            int.TryParse(d, out CTCount);
            if (CTCount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }



        public static bool InsertAbnormal(string AW_TYPE, string AW_DOC_NO, string AW_REF_DOC_NO, string AW_MODE, string AW_TRUCK, string AW_WB_NO, string AW_STATUS, string AW_REASON, string AW_LOC_CD, string AW_REF_LOC_CD, string AW_FST_REMARKS)
        {
            if (!CheckAbnormal(AW_TYPE, AW_DOC_NO, AW_WB_NO, AW_REASON))
            {
                DateTime dt = GetCrussDate();
                int CTCount;
                string Query = "INSERT INTO ABNORMAL_WMNT (    AW_TYPE,          AW_DOC_NO,  AW_DATE_TIME,          AW_DATE,                  AW_TIME,          AW_REF_DOC_NO,          AW_MODE,          AW_TRUCK,          AW_WB_NO,          AW_STATUS,          AW_REASON,  AW_ACTION,         AW_LOC_CD,          AW_REF_LOC_CD, AW_FST_REMARKS)";
                Query += "                 VALUES('" + AW_TYPE + "','" + AW_DOC_NO + "',        getdate(),   '" + dt.ToString("yyyy-MM-dd") + "',FORMAT(getdate(),'HHmm'),'" + AW_REF_DOC_NO + "','" + AW_MODE + "','" + AW_TRUCK + "','" + AW_WB_NO + "','" + AW_STATUS + "','" + AW_REASON + "',       '0','" + AW_LOC_CD + "','" + AW_REF_LOC_CD + "','" + AW_FST_REMARKS + "')";
                CTCount = oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
                if (CTCount > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return true;
            }
        }





        public static bool UpdateAbnormalStatus(string AW_DOC_NO, int ParaId)
        {
            string ReasonCode = "";
            string FinalDocNo = "";
            if (ParaId == 210) //CONSECUTIVE GROSS WEIGHT DIFFRENCE-RECEIPT
            {
                ReasonCode = "1";
                FinalDocNo = oracle.OracleDb.get_String("select TT_CHLN from VIB_T_TOKEN where TT_NO='" + AW_DOC_NO + "'", Constr.constr);
            }
            else if (ParaId == 262)//CENTRE TRUCK TARE WEIGHT DIFFERENCE
            {
                ReasonCode = "2";
                FinalDocNo = oracle.OracleDb.get_String("select t_challan from VIB_TRUCKDAT where T_Token='" + AW_DOC_NO + "'", Constr.constr);
            }
            else if (ParaId == 155)//TARE TIME AND NEXT TOKEN TIME DIFFERENCE OF SAME CENTRE TRUCK
            {
                ReasonCode = "3";
                FinalDocNo = AW_DOC_NO;
            }
            else if (ParaId == 104) //MIN TIME GAP BETWEEN GROSS TARE TIME-PURCHASE //MAX TI ME GAP BETWEEN GROSS TARE TIME-PURCHASE
            {
                ReasonCode = "4,5";
                FinalDocNo = oracle.OracleDb.get_String("SELECT gr_indno FROM VIB_GROSS where gr_token='" + AW_DOC_NO + "'", Constr.constr);
            }
            else if (ParaId == 254)//MIN TIME GAP BETWEEN GROSS TARE TIME- RECEIPT //MAX TIME GAP BETWEEN GROSS TARE TIME- RECEIPT
            {
                ReasonCode = "6,7";
                FinalDocNo = oracle.OracleDb.get_String("select t_challan from VIB_TRUCKDAT where T_Token='" + AW_DOC_NO + "'", Constr.constr);
            }
            else if (ParaId == 54)//MAX TIME GAP BETWEEN TOKEN GROSS TIME-PURCHASE
            {
                ReasonCode = "8";
                FinalDocNo = oracle.OracleDb.get_String("SELECT tk_indno FROM VIB_TOKEN where tk_no='" + AW_DOC_NO + "'", Constr.constr);
            }
            else if (ParaId == 204)//MAX TIME GAP BETWEEN TOKEN GROSS TIME-RECEIPT
            {
                ReasonCode = "9";
                FinalDocNo = oracle.OracleDb.get_String("select TT_CHLN from VIB_T_TOKEN where TT_NO='" + AW_DOC_NO + "'", Constr.constr);
            }
            else if (ParaId == 106) //MINIMUM TARE FOR PURCHASE
            {
                ReasonCode = "12";
                FinalDocNo = oracle.OracleDb.get_String("SELECT gr_indno FROM VIB_GROSS where gr_token='" + AW_DOC_NO + "'", Constr.constr);
            }
            else if (ParaId == 64)//MAXIMUM TIME B/W TOKEN TO GROSS PURCHASE
            {
                ReasonCode = "14";
                FinalDocNo = oracle.OracleDb.get_String("SELECT tk_indno FROM VIB_TOKEN where tk_no='" + AW_DOC_NO + "'", Constr.constr);
            }
            else if (ParaId == 61)//CONSECUTIVE GROSS WEIGHT DIFFRENCE-PURCHASE
            {
                ReasonCode = "21";
                FinalDocNo = oracle.OracleDb.get_String("SELECT tk_indno FROM VIB_TOKEN where tk_no='" + AW_DOC_NO + "'", Constr.constr);
            }
            else if (ParaId == 58)//UNSERIAL TOKEN TO GROSS  -PURCHASE
            {
                ReasonCode = "51";
                FinalDocNo = oracle.OracleDb.get_String("SELECT tk_indno FROM VIB_TOKEN where tk_no='" + AW_DOC_NO + "'", Constr.constr);
            }
            else if (ParaId == 207)//UNSERIAL TOKEN TO GROSS  -RECEIPT
            {
                ReasonCode = "52";
                FinalDocNo = oracle.OracleDb.get_String("select TT_CHLN from VIB_T_TOKEN where TT_NO='" + AW_DOC_NO + "'", Constr.constr);
            }
            string Query = "update ABNORMAL_WMNT set aw_action=1 where aw_doc_no='" + FinalDocNo + "' and aw_reason in(" + ReasonCode + ") and ISNULL(aw_action,0)=0";
            if (ReasonCode.Length > 0 && FinalDocNo.Length > 0)
            {
                int CTCount = oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
                if (CTCount > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }
        public static bool CheckAbnormalStatus(string AW_TYPE, string AW_DOC_NO, string aw_reason)
        {
            string Query = "SELECT COUNT(*) FROM ABNORMAL_WMNT WHERE AW_TYPE='" + AW_TYPE + "' AND AW_DOC_NO='" + AW_DOC_NO + "' AND AW_REASON='" + aw_reason + "' AND AW_ACTION=0";
            int CTCount = 0;
            int.TryParse(oracle.OracleDb.get_String(Query, Constr.constr), out CTCount);
            if (CTCount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool CheckAbnormalAllow(string AW_TYPE, string AW_DOC_NO, string aw_reason, bool Check = true)
        {
            if (!Check)
            {
                return false;
            }
            string Query = "SELECT COUNT(*) FROM ABNORMAL_WMNT WHERE AW_TYPE='" + AW_TYPE + "' AND AW_DOC_NO='" + AW_DOC_NO + "' AND AW_REASON='" + aw_reason + "' AND AW_ACTION=1";
            int CTCount = 0;
            int.TryParse(oracle.OracleDb.get_String(Query, Constr.constr), out CTCount);
            if (CTCount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #region Other Weightment Abnormal
        public static bool CheckAbnormalAllow_Oth(string AW_DOC_NO, string aw_reason, bool Check = true)
        {
            if (!Check)
            {
                return false;
            }
            string Query = "SELECT COUNT(*) FROM OTH_ABNORMAL_WMNT WHERE AW_DOC_NO='" + AW_DOC_NO + "' AND AW_REASON='" + aw_reason + "' AND AW_ACTION=1";
            int CTCount = 0;
            int.TryParse(oracle.OracleDb.get_String(Query, Constr.constr), out CTCount);
            if (CTCount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static int GetAllowSugarDiff_Oth(string AW_DOC_NO, string aw_reason)
        {

            string Query = "SELECT AW_SUG_DIFF FROM OTH_ABNORMAL_WMNT WHERE AW_DOC_NO='" + AW_DOC_NO + "' AND AW_REASON='" + aw_reason + "' AND AW_ACTION=1";
            int SugDiff = 0;
            int.TryParse(oracle.OracleDb.get_String(Query, Constr.constr), out SugDiff);
            return SugDiff;
        }
        public static bool CheckAbnormalStatus_OTH(string AW_DOC_NO, string aw_reason)
        {
            string Query = "SELECT COUNT(*) FROM OTH_ABNORMAL_WMNT WHERE AW_DOC_NO='" + AW_DOC_NO + "' AND AW_REASON='" + aw_reason + "' AND AW_ACTION=0";
            int CTCount = 0;
            int.TryParse(oracle.OracleDb.get_String(Query, Constr.constr), out CTCount);
            if (CTCount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool InsertAbnormal_Oth(string AW_DOC_NO, string AW_REF_DOC_NO, string AW_TRUCK, string AW_WB_NO, string AW_STATUS, string AW_REASON, string AW_FST_REMARKS, string AW_SUG_DIFF = "0")
        {
            if (!CheckAbnormal_OTH(AW_DOC_NO, AW_REASON))
            {
                // DateTime dt = GetCrussDate();
                int CTCount;
                string Query = "INSERT INTO OTH_ABNORMAL_WMNT (            AW_DOC_NO,  AW_DATE_TIME,       AW_DATE,                  AW_TIME,          AW_REF_DOC_NO,           AW_TRUCK,          AW_WB_NO,          AW_STATUS,          AW_REASON,  AW_ACTION,                     AW_FST_REMARKS,AW_SUG_DIFF)";
                Query += "                 VALUES(               '" + AW_DOC_NO + "',        getdate(),  CAST(getdate() AS DATE),Format(getdate(),'HHmm'),'" + AW_REF_DOC_NO + "','" + AW_TRUCK + "','" + AW_WB_NO + "','" + AW_STATUS + "','" + AW_REASON + "',       '0',                 '" + AW_FST_REMARKS + "','" + AW_SUG_DIFF + "')";
                CTCount = oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
                if (CTCount > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return true;
            }
        }
        public static bool CheckAbnormal_OTH(string aw_doc_no, string aw_reason)
        {
            int CTCount;
            string Query = "select count(*) from OTH_ABNORMAL_WMNT where  aw_doc_no='" + aw_doc_no + "' and  aw_reason='" + aw_reason + "'";
            string d = oracle.OracleDb.get_String(Query, Constr.constr);
            int.TryParse(d, out CTCount);
            if (CTCount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #region Other Weightment Without Token Abnormal
        public static bool InsertAbnormalTruck_Oth(string AW_DOC_NO, string AW_REF_DOC_NO, string AW_TRUCK, string AW_WB_NO, string AW_STATUS, string AW_REASON, string AW_FST_REMARKS)
        {
            if (!CheckAbnormalTruck_OTH(AW_DOC_NO, AW_TRUCK, AW_REASON))
            {
                // DateTime dt = GetCrussDate();
                int CTCount;
                string Query = "INSERT INTO OTH_ABNORMAL_WMNT (            AW_DOC_NO,  AW_DATE_TIME,       AW_DATE,                  AW_TIME,          AW_REF_DOC_NO,           AW_TRUCK,          AW_WB_NO,          AW_STATUS,          AW_REASON,  AW_ACTION,                     AW_FST_REMARKS)";
                Query += "                 VALUES(               '" + AW_DOC_NO + "',        getdate(),  CAST(getdate() AS DATE),Format(getdate(),'HHmm'),'" + AW_REF_DOC_NO + "','" + AW_TRUCK + "','" + AW_WB_NO + "','" + AW_STATUS + "','" + AW_REASON + "',       '0',                 '" + AW_FST_REMARKS + "')";
                CTCount = oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
                if (CTCount > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return true;
            }
        }
        public static bool CheckAbnormalTruck_OTH(string aw_doc_no, string Truck, string aw_reason)
        {
            int CTCount;
            string Query = "select count(*) from OTH_ABNORMAL_WMNT where  aw_doc_no='" + aw_doc_no + "' AND AW_TRUCK='" + Truck + "'  and  aw_reason='" + aw_reason + "'";
            string d = oracle.OracleDb.get_String(Query, Constr.constr);
            int.TryParse(d, out CTCount);
            if (CTCount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool CheckAbnormalStatusWTruck_OTH(string AW_DOC_NO, string Truck, string aw_reason)
        {
            string Query = "SELECT COUNT(*) FROM OTH_ABNORMAL_WMNT WHERE AW_DOC_NO='" + AW_DOC_NO + "' AND AW_TRUCK='" + Truck + "' AND AW_REASON='" + aw_reason + "' AND AW_ACTION=0";
            int CTCount = 0;
            int.TryParse(oracle.OracleDb.get_String(Query, Constr.constr), out CTCount);
            if (CTCount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool CheckAbnormalAllowTruck_Oth(string AW_DOC_NO, string Truck, string aw_reason)
        {
            string Query = "SELECT COUNT(*) FROM OTH_ABNORMAL_WMNT WHERE AW_DOC_NO='" + AW_DOC_NO + "' and aw_truck='" + Truck + "' AND AW_REASON='" + aw_reason + "' AND AW_ACTION=1";
            int CTCount = 0;
            int.TryParse(oracle.OracleDb.get_String(Query, Constr.constr), out CTCount);
            if (CTCount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #endregion

        public static bool getTRANS_BYPASS(int Type, string DocumentNo)
        {
            string Query = "SELECT COUNT(*) FROM TRANS_BYPASS WHERE TB_DOCNO='" + DocumentNo + "' AND tb_bypass_type='" + Type + "'";
            int CTCount = 0;
            int.TryParse(oracle.OracleDb.get_String(Query, Constr.constr), out CTCount);
            if (CTCount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static DateTime getTRANS_BYPASSEntDt(int Type, string DocumentNo)
        {
            string Query = "SELECT ISNULL(TB_ENTDT,'01-JAN-1900') FROM TRANS_BYPASS WHERE TB_DOCNO='" + DocumentNo + "' AND tb_bypass_type='" + Type + "'";
            DateTime DT = new DateTime(); ;
            string datastr = oracle.OracleDb.get_String(Query, Constr.constr);
            if (datastr != null && datastr.Length > 0)
            {
                DT = Convert.ToDateTime(datastr);
            }
            return DT;
        }



        public static bool InsertTRANS_BYPASS(int tb_trans_type, string tb_centre, string tb_docno, DateTime tb_docdt, string tb_villcd, string tb_grwcd, string tb_mode, string tb_categ, string tb_truck, string tb_bypass_type, string tb_bypass_desc, string tb_app_by, string tb_app_remark)
        {
            if (tb_app_remark == "")
            {
                tb_app_remark = " ";
            }
            string Query = "INSERT INTO TRANS_BYPASS(tb_trans_type,tb_centre,tb_docno,tb_docdt,tb_villcd,tb_grwcd,tb_mode,tb_categ,tb_truck,tb_entdt,tb_entopr,tb_bypass_type,tb_bypass_desc,tb_app_by,tb_app_remark)" +
                                             " VALUES('" + tb_trans_type + "','" + tb_centre + "','" + tb_docno + "','" + tb_docdt.ToString("dd-MMM-yy") + "','" + tb_villcd + "','" + tb_grwcd + "','" + tb_mode + "','" + tb_categ + "','" + tb_truck + "',getdate(),'" + Constr.currentuser + "','" + tb_bypass_type + "','" + tb_bypass_desc + "','" + tb_app_by + "','" + tb_app_remark + "')";
            int CTCount = oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
            if (CTCount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public static bool InsertAUDIT_TXN(string AUD_TXN_NUMBER, string AUD_WT_TYPE, string AUD_WEIGHT, string AUD_WB_NO, string AUD_OPER, string AUD_CARD_NO, string AUD_CARD_TYPE)
        {
            int CTCount;
            string Query = "INSERT INTO AUDIT_TXN(       AUD_TXN_NUMBER,      AUD_WT_DATE,              AUD_WT_TIME,          AUD_WT_TYPE,          AUD_WEIGHT,          AUD_WB_NO,          AUD_OPER,          AUD_CARD_NO,  AUD_CARD_TYPE)";
            Query += "                 VALUES('" + AUD_TXN_NUMBER + "',   CAST(getdate() AS DATE), FORMAT(getdate(),'HHMM'),'" + AUD_WT_TYPE + "','" + AUD_WEIGHT + "','" + AUD_WB_NO + "','" + AUD_OPER + "','" + AUD_CARD_NO + "','" + AUD_CARD_TYPE + "')";
            CTCount = oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
            if (CTCount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool InsertAUDIT_TXN_OTHER(string AUD_TXN_NUMBER, string AUD_WT_TYPE, string AUD_WEIGHT, string AUD_WB_NO, string AUD_OPER, string AUD_CARD_NO)
        {
            int CTCount;
            string Query = "INSERT INTO AUDIT_TXN_OTH(       AUD_TXN_NUMBER,      AUD_WT_DATE,              AUD_WT_TIME,          AUD_WT_TYPE,          AUD_WEIGHT,          AUD_WB_NO,          AUD_OPER,          AUD_CARD_NO,AUD_WT_DATETIME)";
            Query += "                 VALUES('" + AUD_TXN_NUMBER + "',   CAST(getdate() AS DATE), Format(getdate(),'HHmm'),'" + AUD_WT_TYPE + "','" + AUD_WEIGHT + "','" + AUD_WB_NO + "','" + AUD_OPER + "','" + AUD_CARD_NO + "',getdate())";
            CTCount = oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
            if (CTCount > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static void setLogin()
        {
            oracle.OracleDb.ExecuteNonQuery("update VIBUSERS set MACHINE='" + HostName + "',LAST_LOGIN_DATE=GETDATE(),ISLOGIN=1 where upper(USER_LOGIN)='" + Constr.currentuser.ToUpper() + "'", Constr.constr);
            oracle.OracleDb.ExecuteNonQuery("INSERT INTO User_log(Usr_loginid,Usr_machine,Usr_logInDtTm)VALUES('" + Constr.currentuser + "','" + HostName + "',GETDATE())", Constr.constr);
        }
        public static void setLogOut()
        {
            oracle.OracleDb.ExecuteNonQuery("update VIBUSERS set ISLOGIN=0 where upper(USER_LOGIN)='" + Constr.currentuser.ToUpper() + "'", Constr.constr);
            oracle.OracleDb.ExecuteNonQuery("update User_log set USR_LOGOUTDTTM=GETDATE() where USR_LOGINID='" + Constr.currentuser.ToUpper() + "' AND USR_LOGINDTTM=(SELECT MAX(USR_LOGINDTTM) FROM User_log where USR_LOGINID='" + Constr.currentuser.ToUpper() + "' )", Constr.constr);
        }

        #endregion

        #region PurchyPrint
        PurchyPrinting purchyprinting = new PurchyPrinting();
        PurchyPrintRoot purchyformat = null;
        PurchyPrintPage page = null;

        string getFormatFileName(int Tran)
        {
            string FileName = "";
            switch (Tran)
            {
                case 1: FileName = "VIEW_TOKEN_PRINT.purformat"; break;
                case 2: FileName = "VIEW_GROSS_PRINT.purformat"; break;
                case 3: FileName = "VIEW_MILLPUR_PRINT.purformat"; break;
                case 4: FileName = "VIEW_TTOKEN_PRINT.purformat"; break;
                case 5: FileName = "VIEW_TGROSS_PRINT.purformat"; break;
                case 6: FileName = "VIEW_TRUCK_PRINT.purformat"; break;
                case 7: FileName = "VIEW_EXITGATEPASS_PRINT.purformat"; break;
                case 50: FileName = "VIEW_PRESSMUD_PRINT.purformat"; break;
                case 51: FileName = "VIEW_OTH_GATEPASS_PRINT.purformat"; break;
                case 52: FileName = "VIEW_OTH_WEIGHT_PRINT.purformat"; break;
                case 53: FileName = "VIEW_OTH_WEIGHT_CANCEL_PRINT.purformat"; break;
                case 54: FileName = "VIEW_DIST_GATEPASS_PRINT.purformat"; break;
                default: FileName = ""; break;
            }
            return FileName;
        }
        string getPrintFileName(int Tran)
        {
            string FileName = "print.vib";
            //switch (Tran)
            //{
            //    case 1: FileName = "Token.txt"; break;
            //    case 2: FileName = "GROSS.txt"; break;
            //    case 3: FileName = "MILLPUR.txt"; break;
            //    case 4: FileName = "TTOKEN.txt"; break;
            //    case 5: FileName = "TGROSS.txt"; break;
            //    case 6: FileName = "TTRUCK.txt"; break;
            //    default: FileName = "test.txt"; break;
            //}
            return FileName;
        }
        private void PrintPageHandler(object sender, PrintPageEventArgs e)
        {
            // Add your data to be printed here
            string dataToPrint = File.ReadAllText("print.vib");

            // Set the font and brush
            Font font = new Font(GWControl.FONTFAMILY, GWControl.FONTSIZE);
            Brush brush = Brushes.Black;

            // Set the starting point (adjust as needed)
            PointF point = new PointF(100, 100);

            // Draw the text on the page
            e.Graphics.DrawString(dataToPrint, font, brush, point);
        }
        public void GetPurchyData(int Tran, DataTable PurchyData)
        {
            string Data = "";
            string FileName = getFormatFileName(Tran);
            if (!LoadDesignFromFile(FileName))
            {
                return;
            }
            StringBuilder strb = new StringBuilder();
            //strb.Append(VibrantLib.print.Printtolpt.crpf);
            List<ValueElement> valueelements = new List<ValueElement>();
            foreach (Element ele in page.ViewElement)
            {
                valueelements.Add((ValueElement)ele);
            }
            valueelements = valueelements.Where(o => o.Row > 0 && o.Column > 0 && o.Value.Trim().Length > 0).OrderBy(o => o.Row).ThenBy(t => t.Column).ToList();
            DataRow row = PurchyData.Rows[0];
            for (int i = 1; i <= page.Lines; i++)
            {
                var rowelements = valueelements.Where(w => w.Row == i).ToList();
                string line = "";
                int column = 0;
                foreach (var rowelement in rowelements)
                {
                    int padleft = rowelement.Column - column;
                    if (padleft > 0)
                        line += "".PadLeft(padleft, ' ');

                    column = rowelement.Column;

                    if (rowelement.ViewType == elementtype.columnvalue.ToString())
                    {
                        if (row[rowelement.Value] != null)
                        {
                            // MessageBox.Show(row[rowelement.Value].GetType().ToString());
                            string value = "";
                            if (row[rowelement.Value].GetType() == typeof(DateTime))
                            {
                                value = DateTime.Parse(row[rowelement.Value].ToString()).ToString("dd/MM/yyyy");
                            }
                            else
                                value = row[rowelement.Value].ToString();
                            line += value;
                            column += value.Length;
                        }
                        else
                        {
                            line += "#";
                            column += 1;
                        }

                    }
                    else
                    {
                        line += rowelement.Value;
                        column += rowelement.Value.Length;
                    }
                }
                //if (purchycount == page.Purchyies && i == page.Lines - 1)
                //{
                //    purchycount = 0;
                //    line += VibrantLib.print.Printtolpt.crpf;
                //    strb.Append(line);
                //    break;
                //}
                strb.AppendLine(line);
            }
            Data = strb.ToString();
            if (Data.Trim().Length > 0)
            {
                FileName = getPrintFileName(Tran);
                StreamWriter writer = new StreamWriter(FileName);
                writer.Write(strb.ToString());
                writer.Close();
                //VibrantLib.print.Printtolpt.Print(Data);
                GWControl.KANTA_GRAPHICS_PRINT = 1;
                if (GWControl.KANTA_GRAPHICS_PRINT == 1)
                {
                    PrintDocument pd = new PrintDocument();
                    pd.PrintPage += new PrintPageEventHandler(PrintPageHandler);

                    PrintDialog printDialog = new PrintDialog();
                    pd.Print();
                }
                else
                {
                    string RunFile = "PRINT_";
                    if (KANTA_LPTPURCHASE != null)
                    {
                        if (Tran > 3)
                        {
                            RunFile += KANTA_LPTPURCHASE.Trim() + ".bat";

                        }
                        else
                        {
                            RunFile += KANTA_LPTCENTRE.Trim() + ".bat";
                        }
                    }
                    else
                    {
                        RunFile += "LPT1".Trim() + ".bat";
                    }
                    System.Diagnostics.Process.Start(RunFile);
                }
            }
            else
            {
                MessageBox.Show("Data Not Found");
            }


            //System.Diagnostics.Process.Start("test.txt");

        }


        private bool LoadDesignFromFile(string filename)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(PurchyPrintRoot));
                StreamReader reader = new StreamReader(filename);
                purchyformat = (PurchyPrintRoot)serializer.Deserialize(reader);
                page = purchyformat.Report.Page;
                List<Element> elements = purchyformat.Report.Page.ViewElement;

                reader.Close();
                foreach (Element element in elements)
                {
                    if (element.GetType() == typeof(ValueElement))
                    {
                        ValueElement valueelement = (ValueElement)element;
                        Label currentlabel = new Label()
                        {
                            Text = valueelement.Value,
                            Top = valueelement.PointY,
                            Left = valueelement.PointX,
                            AutoSize = true,
                            Padding = new Padding(0),
                            Margin = new Padding(0)
                        };

                        ValueElement ve = new ValueElement()
                        {
                            Name = valueelement.Name,
                            ViewType = valueelement.ViewType,
                            Value = valueelement.Value
                        };
                        currentlabel.Tag = ve;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
        #endregion

        #region Exception Log Print
        public static void ExceptionLog(string text)
        {
            try
            {
                string path = "ErrorLog.txt";
                using (StreamWriter writer = new StreamWriter(path, true))
                {
                    writer.WriteLine(string.Format(text));
                    writer.Close();
                }
            }
            catch (Exception ex)
            {
            }

        }
        #endregion

        #region UserManagement
        public static DataTable getActionUser(string User)
        {
            string Query = @"SELECT AM_CODE,AM_NAME,AU_UCODE,am_desc,(case when ISNULL(AU_UCODE,'')='' then 0 else 1 end)Active  FROM ActionMenu left outer join ActionUser on AM_CODE=AU_AMCODE 
WHERE(AU_UCODE ='" + User + "' OR AU_UCODE IS NULL) AND ISNULL(AM_STATUS,0)= 1  ";
            return OracleDb.get_Table(Query, Constr.constr);
        }
        #endregion

        #region ResetPara
        public static void ResetValue(string conid, string convalue, Int64 oldValue)
        {
            VibrantLib.Classes.ParamControl param = new VibrantLib.Classes.ParamControl();
            param.InsertLog(conid, convalue, oldValue, Constr.currentuser);
            param.UpdateControl(conid, convalue);
        }
        #endregion

        #region ParameterLimit

        class ParameterLimit
        {
            public int PID { get; set; }
            public Int64 MinValue { get; set; }
            public Int64 MaxValue { get; set; }
        }
        static void setParameterLimit()
        {
            objList = new List<ParameterLimit>();
            objList.Add(new ParameterLimit { PID = 1, MinValue = 0, MaxValue = 5 });
            objList.Add(new ParameterLimit { PID = 2, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 3, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 4, MinValue = 0, MaxValue = 999999999 });
            objList.Add(new ParameterLimit { PID = 5, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 6, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 7, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 8, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 9, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 10, MinValue = 0, MaxValue = 99 });
            objList.Add(new ParameterLimit { PID = 11, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 12, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 13, MinValue = 0, MaxValue = 999 });
            objList.Add(new ParameterLimit { PID = 14, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 15, MinValue = 0, MaxValue = 3 });
            objList.Add(new ParameterLimit { PID = 16, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 17, MinValue = 0, MaxValue = 900 });
            objList.Add(new ParameterLimit { PID = 18, MinValue = 0, MaxValue = 2359 });
            objList.Add(new ParameterLimit { PID = 19, MinValue = 0, MaxValue = 2359 });
            objList.Add(new ParameterLimit { PID = 20, MinValue = 0, MaxValue = 900 });
            objList.Add(new ParameterLimit { PID = 21, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 22, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 23, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 24, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 25, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 26, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 27, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 28, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 29, MinValue = 0, MaxValue = 99999999 });
            objList.Add(new ParameterLimit { PID = 30, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 31, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 32, MinValue = 0, MaxValue = 1 });
            //objList.Add(new ParameterLimit { PID = 33, MinValue = 0, MaxValue = 999999999999 });
            objList.Add(new ParameterLimit { PID = 34, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 35, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 36, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 37, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 38, MinValue = 0, MaxValue = 999 });
            objList.Add(new ParameterLimit { PID = 39, MinValue = 0, MaxValue = 9999 });

            objList.Add(new ParameterLimit { PID = 51, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 52, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 53, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 54, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 55, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 56, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 57, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 59, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 60, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 62, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 65, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 66, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 67, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 68, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 69, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 70, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 71, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 72, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 73, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 74, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 75, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 76, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 77, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 78, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 101, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 102, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 103, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 105, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 108, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 109, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 110, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 111, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 112, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 113, MinValue = 0, MaxValue = 999999999 });
            objList.Add(new ParameterLimit { PID = 114, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 115, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 116, MinValue = 0, MaxValue = 9 });
            objList.Add(new ParameterLimit { PID = 117, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 118, MinValue = 0, MaxValue = 9000 });
            objList.Add(new ParameterLimit { PID = 119, MinValue = 0, MaxValue = 1 });

            objList.Add(new ParameterLimit { PID = 151, MinValue = 0, MaxValue = 9 });
            objList.Add(new ParameterLimit { PID = 152, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 153, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 154, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 156, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 157, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 158, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 159, MinValue = 0, MaxValue = 999999999 });
            objList.Add(new ParameterLimit { PID = 161, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 162, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 163, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 164, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 165, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 166, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 167, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 168, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 169, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 170, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 171, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 172, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 173, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 174, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 175, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 176, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 201, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 202, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 203, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 205, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 206, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 208, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 209, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 211, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 214, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 215, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 216, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 217, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 218, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 219, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 220, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 221, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 222, MinValue = 0, MaxValue = 1 });

            objList.Add(new ParameterLimit { PID = 251, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 252, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 253, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 254, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 255, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 258, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 259, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 260, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 261, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 263, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 264, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 265, MinValue = 0, MaxValue = 999999999 });
            objList.Add(new ParameterLimit { PID = 266, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 267, MinValue = 0, MaxValue = 1 });


            objList.Add(new ParameterLimit { PID = 301, MinValue = 0, MaxValue = 9000000 });
            objList.Add(new ParameterLimit { PID = 302, MinValue = 0, MaxValue = 900000 });
            objList.Add(new ParameterLimit { PID = 303, MinValue = 1, MaxValue = 100 });
            objList.Add(new ParameterLimit { PID = 304, MinValue = 1, MaxValue = 1000 });
            objList.Add(new ParameterLimit { PID = 305, MinValue = 0, MaxValue = 100 });
            objList.Add(new ParameterLimit { PID = 306, MinValue = 0, MaxValue = 1000 });
            objList.Add(new ParameterLimit { PID = 307, MinValue = 0, MaxValue = 100 });
            objList.Add(new ParameterLimit { PID = 308, MinValue = 0, MaxValue = 7 });
            objList.Add(new ParameterLimit { PID = 309, MinValue = 0, MaxValue = 2359 });
            objList.Add(new ParameterLimit { PID = 310, MinValue = 0, MaxValue = 2359 });
            objList.Add(new ParameterLimit { PID = 311, MinValue = 0, MaxValue = 100 });
            objList.Add(new ParameterLimit { PID = 312, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 313, MinValue = 0, MaxValue = 10 });

            objList.Add(new ParameterLimit { PID = 351, MinValue = 0, MaxValue = 900 });
            objList.Add(new ParameterLimit { PID = 352, MinValue = 0, MaxValue = 1000 });
            objList.Add(new ParameterLimit { PID = 353, MinValue = 0, MaxValue = 1000 });
            objList.Add(new ParameterLimit { PID = 354, MinValue = 0, MaxValue = 200 });
            objList.Add(new ParameterLimit { PID = 355, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 356, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 357, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 358, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 359, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 360, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 361, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 362, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 363, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 364, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 365, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 366, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 367, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 368, MinValue = 0, MaxValue = 3 });
            objList.Add(new ParameterLimit { PID = 369, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 370, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 371, MinValue = 0, MaxValue = 999 });
            objList.Add(new ParameterLimit { PID = 372, MinValue = 0, MaxValue = 999 });
            objList.Add(new ParameterLimit { PID = 373, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 374, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 375, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 376, MinValue = 0, MaxValue = 9999 });
            objList.Add(new ParameterLimit { PID = 377, MinValue = 0, MaxValue = 7 });
            objList.Add(new ParameterLimit { PID = 377, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 378, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 379, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 380, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 381, MinValue = 0, MaxValue = 60 });
            objList.Add(new ParameterLimit { PID = 382, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 383, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 384, MinValue = 0, MaxValue = 99999999});



            objList.Add(new ParameterLimit { PID = 401, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 402, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 403, MinValue = 0, MaxValue = 3 });
            objList.Add(new ParameterLimit { PID = 404, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 405, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 406, MinValue = 0, MaxValue = 300 });
            objList.Add(new ParameterLimit { PID = 407, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 408, MinValue = 0, MaxValue = 99 });


            objList.Add(new ParameterLimit { PID = 501, MinValue = 10, MaxValue = 100 });
            objList.Add(new ParameterLimit { PID = 502, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 503, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 504, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 505, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 506, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 507, MinValue = 0, MaxValue = 2 });
            objList.Add(new ParameterLimit { PID = 508, MinValue = 0, MaxValue = 99999 });
            objList.Add(new ParameterLimit { PID = 509, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 510, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 511, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 512, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 513, MinValue = 706, MaxValue = 708 });
            objList.Add(new ParameterLimit { PID = 514, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 515, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 516, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 517, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 518, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 519, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 704, MinValue = 0, MaxValue = 1 });
            objList.Add(new ParameterLimit { PID = 705, MinValue = 0, MaxValue = 1 });
        }
        #endregion

    }
}