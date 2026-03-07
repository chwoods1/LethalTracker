from django.contrib import admin
from .models import MatchRecord
from .models import SteamProfileCache

admin.site.register(MatchRecord)
admin.site.register(SteamProfileCache)