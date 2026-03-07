import os
import re
import requests
from datetime import timedelta
from django.utils.timezone import now
from .models import SteamProfileCache

STEAM_API_KEY = os.environ.get("STEAM_API_KEY")
STEAM_API_URL = 'https://api.steampowered.com/ISteamUser/GetPlayerSummaries/v0002'

def get_steam_profile(steam_id):
    # Check if the profile is cached
    try:
        print("searching for cached profile")
        cached_profile = SteamProfileCache.objects.get(steamID=steam_id)
        if now() - cached_profile.lastUpdated < timedelta(days=7):
            print("returned cached profile")
            return cached_profile
    except SteamProfileCache.DoesNotExist:
        print("cached profile not found")
        pass
    
    # Fetch fresh data from the Steam API
    print(f"{STEAM_API_URL}/?key={STEAM_API_KEY}&steamids={steam_id}")
    response = requests.get(f"{STEAM_API_URL}/?key={STEAM_API_KEY}&steamids={steam_id}")

    data = response.json()
    if response.status_code == 200 and 'response' in data and 'players' in data['response']:
        player = data['response']['players'][0]
        nickname = player['personaname']
        profile_picture = player['avatar']

        # Save or update the cached profile
        cached_profile, _ = SteamProfileCache.objects.update_or_create(
            steamID=steam_id,
            defaults={
                'nickname': player.get("personaname", "Unknown"),
                'profilePicSmall': player.get("avatar", "" ),
                'profilePicMedium': player.get("avatarmedium", "" ),
                'profilePicLarge': player.get("avatarfull", "" )
            }
        )
        return cached_profile
    else:
        raise Exception('Failed to fetch data from Steam API')
    
def clean_cause_of_death(text):
    # Remove "AdvancedCauseOfDeath(...)" wrapper
    text = re.sub(r'AdvancedCauseOfDeath\((.*?)\)', r'\1', text)
    # Remove "DeathEnemy" or "Death" from the remaining string
    text = re.sub(r'DeathEnemy|DeathOther|DeathPlayer|Death', '', text)
    return text

def remove_level_number(text):
    # Remove "Level" followed by a number
    text = re.sub(r'Level\d+', '', text)
    return text