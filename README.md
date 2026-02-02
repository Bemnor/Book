i included a postman collection for convenience.

these are the urls for the API;

for getAll/post
http://localhost:5156/books

for get/put/del
http://localhost:5156/books/{isbn}

for report
http://localhost:5156/report/books

______________________________
USAGE
______________________________
to use just "git clone" the repo
type "cd .\Book\api\"
then "dotnet run"
______________________________



MISC NOTES
__________
used bookstorexml:path in appsettings to avoid hardcoding the db file environment access.
makes it easier to tweak instead of having to dig into compiled code.





