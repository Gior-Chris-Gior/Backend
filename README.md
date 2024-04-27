TODO: till meet again 
GIOR mikrh fwkia (giorgoul) --  1) connection string global 2) get_friends_request
CHRIS BIG FWKIA -- user_login
GIWR MEGALH FWKIA -- middleware don't crash, signup

use postman

Backend_endpoints

Generall endpoints:
-------------------------------------------------------------
user_role (int user_id) -> role id  GET -- Till friday chris big fwkia

//database_connection_is_active() -> boolean --donts spam pls




Proffesionals-endpoints
--------------------------------------------------------------
session login:
user_login(string username, string pw) -> (cookie )logged in      GET //extra ui page, forgot un, login with email!!!
userRole(userid) -> getUserRole Done

sign_up/new user:
sing_up (username, pw, phone, ..., etc...) -> user_id, status_code
comment: authnetication and checks not an endpoint (happens just in backend)


middleware: TODO BIGDEAL!!!
interact in community:
--------------------------------------------------------------

friends:
user_has_friends(int id) -> list<int> friends  GET
send_firend_request (int id, int id1) -> status_code  POST
accept_friend_request (int id, int id1) -> status_code POST
decline_firend_request (int id, int id1) -> status_code POST
get_friend_requests (int user_id) -> List<user_id> active friends request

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


ConnectionString:
server=ls-4d948f657b2b098eb64f63fbe0a0a866cde68d7c.csozwguafcz0.eu-central-1.rds.amazonaws.com;uid=dbmasteruser;pwd=Ogiorgouleinaimiapapia;database=mydb


