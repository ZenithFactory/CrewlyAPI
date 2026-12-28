pipeline {
    agent any
    parameters {
        string(name: 'APP_URL', defaultValue: '', description: 'App URL')
        string(name: 'APP_CONTROLPANEL_URL', defaultValue: '', description: 'Control Panel URL')
        string(name: 'DEV_DOMAIN', defaultValue: '', description: 'Dev domain')
        string(name: 'EMAIL_HOST', defaultValue: '', description: 'Email host')
        string(name: 'EMAIL_PORT', defaultValue: '465', description: 'Email port')
        string(name: 'EMAIL_USER', defaultValue: '', description: 'Email user')
        password(name: 'EMAIL_PASS', defaultValue: '', description: 'Email password')
        string(name: 'DB_HOST', defaultValue: '', description: 'Database host')
        string(name: 'DB_USER', defaultValue: '', description: 'Database user')
        password(name: 'DB_PASS', defaultValue: '', description: 'Database password')
        string(name: 'DB_NAME', defaultValue: '', description: 'Database name')
        string(name: 'DB_PORT', defaultValue: '', description: 'Database port')
        password(name: 'JWT_SECRET', defaultValue: '', description: 'JWT secret')
        string(name: 'JWT_EXPIRATION_MINUTES', defaultValue: '15', description: 'JWT expiration minutes')
        string(name: 'JWT_EXPIRATION_DAYS', defaultValue: '7', description: 'JWT expiration days')
        string(name: 'TOKEN_EXPIRATION_DAYS', defaultValue: '30', description: 'Refresh token expiration days')
        string(name: 'PORT', defaultValue: '9000', description: 'Port the API will run on')
        choice(name: 'ENV_MODE', choices: ['production', 'development'], description: 'Environment mode')
        booleanParam(name: 'MAINTENANCE_MODE', defaultValue: false, description: 'Maintenance method in case of emergency (true/false)')
        string(name: 'REDIS_HOST', defaultValue: 'redis', description: 'Redis hostname in docker network')
        string(name: 'REDIS_PORT', defaultValue: '6379', description: 'Redis port')
        string(name: 'IGDB_CLIENT_ID', defaultValue: '', description: 'IGDB Twitch Client ID')
        password(name: 'IGDB_CLIENT_SECRET', defaultValue: '', description: 'IGDB Twitch Client Secret')
    }
    stages {
        stage('Generate .env') {
            steps {
                withCredentials([string(credentialsId: 'FIREBASE_CREDENTIALS_SECRET', variable: 'FIREBASE_SECRET_VAL')]) {
                    script {
                        def aspnetEnv = params.ENV_MODE == 'development' ? 'Development' : 'Production'
                        
                        writeFile file: 'CrewlyAPI/.env', text: """ASPNETCORE_ENVIRONMENT=${aspnetEnv}
APP_URL=${params.APP_URL}
APP_CONTROLPANEL_URL=${params.APP_CONTROLPANEL_URL}
DEV_DOMAIN=${params.DEV_DOMAIN}
EMAIL_HOST=${params.EMAIL_HOST}
EMAIL_PORT=${params.EMAIL_PORT}
EMAIL_USER=${params.EMAIL_USER}
EMAIL_PASS=${params.EMAIL_PASS}
DB_HOST=${params.DB_HOST}
DB_USER=${params.DB_USER}
DB_PASS=${params.DB_PASS}
DB_NAME=${params.DB_NAME}
DB_PORT=${params.DB_PORT}
JWT_SECRET=${params.JWT_SECRET}
JWT_EXPIRATION_MINUTES=${params.JWT_EXPIRATION_MINUTES}
JWT_EXPIRATION_DAYS=${params.JWT_EXPIRATION_DAYS}
TOKEN_EXPIRATION_DAYS=${params.TOKEN_EXPIRATION_DAYS}
PORT=${params.PORT}
FIREBASE_CREDENTIALS='${FIREBASE_SECRET_VAL}'
REDIS_HOST=${params.REDIS_HOST}
REDIS_PORT=${params.REDIS_PORT}
IGDB_CLIENT_ID=${params.IGDB_CLIENT_ID}
IGDB_CLIENT_SECRET=${params.IGDB_CLIENT_SECRET}
"""
                        writeFile file: '.env', text: """ENV_MODE=${params.ENV_MODE}
ASPNETCORE_ENVIRONMENT=${aspnetEnv}
PORT=${params.PORT}
"""
                        echo "[Info] -> .env generated for ${params.ENV_MODE} mode on port ${params.PORT}."
                    }
                }
            }
        }

        stage('Build & Deploy') {
            steps {
                script {
                    sh "docker compose down || true"
                    sh "docker compose up -d --build"
                    echo "[Info] -> Deployed on port ${params.PORT}."
                }
            }
        }

        stage('Cleanup') {
            steps {
                sh "rm -f CrewlyAPI/.env"
                sh "rm -f .env"
                sh "docker image prune -f"
            }
        }
    }
    post {
        failure {
            sh "rm -f CrewlyAPI/.env"
            sh "rm -f .env"
        }
    }
}