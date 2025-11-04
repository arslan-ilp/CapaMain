#!/bin/bash

if [[ ! -d certs ]]
then
    mkdir certs
    cd certs/
    if [[ ! -f localhost.pfx ]]
    then
        dotnet dev-certs https -v -ep localhost.pfx -p 64913d86-f274-4cdc-ba2f-b3239a2a89d9 -t
    fi
    cd ../
fi

docker-compose up -d
