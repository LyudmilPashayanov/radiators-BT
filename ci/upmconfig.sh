path=$UPMCONFIG_PATH

echo ${path}
echo "[npmAuth.\"https://verdaccio.bluetea.nl/\"]" > ${path}
echo "email =\"$NPM_TOKEN_EMAIL\"" >> ${path}
echo "token =\"$NPM_TOKEN\"" >> ${path}
echo "alwaysAuth = true" >> ${path}

cat ${path}