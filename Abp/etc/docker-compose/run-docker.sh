#!/bin/bash

if [[ ! -d certs ]]
then
    mkdir certs
    cd certs/
    if [[ ! -f localhost.pfx ]]
    then
        dotnet dev-certs https -v -ep localhost.pfx -p 6c3f4013-1c64-4c04-a652-f1130830cff3 -t
    fi
    cd ../
fi

docker-compose up -d
