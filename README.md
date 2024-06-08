------------------------------------------------------------------------------------------------
TODO Notes:
------------------------------------------------------------------------------------------------

	TODO: till meet again (07.06.2024 11:00?)
 	 GENERAL: application configuration ->fix path in Application Configuration Class PR 50Cent (0.5)
   
	GIOR mikrh fwkia (giorgoul) --  1) get friends list 2)implement authenticastion jwt docs --hash (password)
	CHRIS BIG FWKIA -- 1) sign_up
	GIWR MEGALH FWKIA --1) user_Has_friends DONE 2) remianing friends service strucutre --help querreis from giwr small fwkia

	use postman
	============================================================================================================
	Backend_endpoints

	Generall endpoints:
	-------------------------------------------------------------
	user_role (int user_id) -> role id  GET -- Till friday chris big fwkia

	//database_connection_is_active() -> boolean --donts spam pls




	Proffesionals-endpoints
	--------------------------------------------------------------
	session login:
	user_login(string username, string pw) -> (cookie )logged in      GET //extra ui page, forgot un, login with email!!! HALF_DONE, BLOCKED, AWAITS JWS COOKIE IMPLEMENTATION
	userRole(userid) -> getUserRole DONE

	sign_up/new user:
	sing_up (username, pw, phone, ..., etc...) -> status_code chris BIG FWKIA
	comment: authnetication and checks not an endpoint (happens just in backend)


	middleware: TODO BIGDEAL!!!
	interact in community:
	--------------------------------------------------------------

	friends: -> IMPLEMENTED THE FRIENDS_SERVICE, BOTH METHODS AND CONTROLLERS_
	user_has_friends(int id) -> list<int> friends  GET  HALF DONE
	send_firend_request (int id, int id1) -> status_code  POST NOT HALF DONE
	handle_friend_request (int id, int id1, bool handle) -> status_code POST HALF DONE
	get_friend_requests (int user_id) -> List<user_id> active friends request HALF DONE

	messages:
	post_message(int sender_user, int receiver_user, content, date (always now)) -> status_code , send_notification POST HALF_DONE
	get_last_message(int sender_user, int receiver_user) -> message object DONE
	get_conversation(int sender_user, int receiver_user, int count) -> List<message> REMAINING CHECK

	ping/notify: on new message or liked article or something
	send_notification( user_id, content)  POST 
	get_notifications (int user_id) -> content GET

	see others profiles:
	get_user_profile_data (int id) -> profile_data  GET  DONE

	articles/jobs interaction:
	post_article (int user_id, title, ...) -> article_id,status_code POST
	comment_on_article(int user_id, int article_id, content) -> status_code  POST
	post_job_request( user_id, content) -> job_id, status_code  POST 
	answer_job_request(int user_id, int job_id, content) -> status_code POST
	user_likes_article ( int user_id, int article_id) -> status_code , send_notification GET 

	change/see users configurations: 
	change_un (int user_id, new un_content)- >status_code POST 
	change_pw (int user_id, old_pw, new pw)- >status_code POST 
	change_email/phone/etc (int user_id, new content) -> status_code POST

	get personal settings email/phone/un: 
	get_personal_settings(int user_id) -> json acc attributes DONE


	Mods-endpoint
	--------------------------------------------------------------
	session mod login:
	mod_auth (int key) -> cookie logged in POST


	fetchall_users () -> List<user> users GET
	get_user_every_attribute (int user) -> List<every_attribute> user GET 
	export_user_data(int  user_id) - > Json serialized object ->deserialize to data class GET

	maybe-not sure yet : force_change_user_settings (int  user_id, new content) -> status_code POST

------------------------------------------------------------------------------------------------
General Notes:
------------------------------------------------------------------------------------------------
	ConnectionString:
	server=ls-4d948f657b2b098eb64f63fbe0a0a866cde68d7c.csozwguafcz0.eu-central-1.rds.amazonaws.com;uid=dbmasteruser;pwd=Ogiorgouleinaimiapapia;database=mydb


------------------------------------------------------------------------------------------------
Notes:
------------------------------------------------------------------------------------------------
	->) Application configuration is used till now (03.06.2024) to retrieve connection string, that lies in sqlconfiguration.txt. This txt should be repraced by a vault service, 
	and till then someone has to make the ApplicationConfiguration take it from the txt, because I wrote base code, but it fails, so I set it directly as ConnectionString 
	(in he ApplicationConfiguration Class), though the right one is connectionString.

	->) If faced with errors, make sure that if the TokenVerification is up, you are testing an endpoint through postman and using some verification in headers!!!

	->) Postman Collection regarding: "https://api.postman.com/collections/33898987-6cae52e4-197b-4054-bddb-2455c6685c55?access_key=PMAT-01HZESTP77B1HJBNN0F12AJDWF"
		Please if updating it, note the updates in the Postman Notes below, generate new Link and keep the others up to date,
		also try running your project on localhost port 7136, so we don't lose time changing the portals.




------------------------------------------------------------------------------------------------
PostMan Notes:
------------------------------------------------------------------------------------------------

	Till today (03.06.2024), the collection includes the following:
		getMessage,
		getUserProfile,
		getUserSetting,
		postMessage (not working through postman, please fix this)
