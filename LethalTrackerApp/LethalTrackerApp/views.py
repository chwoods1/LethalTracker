from django.shortcuts import render, redirect
from django.http import JsonResponse
from .forms import HelloForm, StatsForm
import json
from .utils import *
from django.db.models import Count, Avg, Max, Q
from .models import MatchRecord
from django.core.paginator import Paginator
from django.views.decorators.csrf import csrf_exempt
from django.contrib.auth import logout as auth_logout

chozenID = 0

def helloWorld(request):
	if request.method == 'POST':
		form = HelloForm(request.POST)
		if form.is_valid():
			text_field_1_value = form.cleaned_data['text_field_1']
			text_field_2_value = form.cleaned_data['text_field_2']
			return render(request, 'goto.html', {'text_field_1': text_field_1_value, 'text_field_2': text_field_2_value})
	else:
		form = HelloForm()
	return render(request, 'home.html')

def home(request):
	form = HelloForm()
	crt_disabled = request.session.get("crt_disabled", False)
	return render(request, 'home.html', {"crt_disabled": crt_disabled})
	
def stats(request):
	global chozenID
	
	form = StatsForm()
	all_entries = MatchRecord.objects.filter(steamID=chozenID).order_by('timeStamp')
	
	cause_of_death = ["Player", "Gravity", "Blast", "FlowerMan", "Centipede", "Crawler", "HoarderBug", "Jester", "MouthDog", "Puffer", "SandSpider", "SpringMan", "Shot", "Crushed", "Drowning", "Abandoned", "RedLocustBees", "Lightning", "RadMech", "Butler", "Fan", "CompanyCruiser", "ClaySurgeon", "Unknown", "None"]

	#Stats
	death = []
	quota_per = []
	quota_glo = []
	player_count = []
	
	first = True
	
	for entrie in all_entries:
		#Add run
		if entrie.daysPlayed == 1 or first:	
			death.append([0] * len(cause_of_death))
			quota_per.append([])
			quota_glo.append([])
			player_count.append([])
			first = False
		
		#CauseOfDeath
		try: death[-1][cause_of_death.index(entrie.causeOfDeath)] += 1
		except ValueError: print("The CauseOfDeath does not match a recogonized value : " + entrie.causeOfDeath + "in level" + entrie.levelName )
		
		
		if len(quota_per[-1]) != 0:
			quota_per[-1].append(entrie.scrapToShip)
			quota_per[-1][-1] += quota_per[-1][-2]
			player_count[-1].append(0)
			quota_glo[-1].append(quota_glo[-1][-1])
			
			for player in MatchRecord.objects.filter(roundID=entrie.roundID).filter(moonSeed=entrie.moonSeed).filter(daysPlayed=entrie.daysPlayed):
				quota_glo[-1][-1] += player.scrapToShip
				player_count[-1][-1] += 1
			
			continue
		
				
		quota_per[-1].append(entrie.scrapToShip)
		player_count[-1].append(0)
		quota_glo[-1].append(0)
			
		for player in MatchRecord.objects.filter(roundID=entrie.roundID).filter(moonSeed=entrie.moonSeed).filter(daysPlayed=entrie.daysPlayed):
			quota_glo[-1][-1] += player.scrapToShip
			player_count[-1][-1] += 1

	
	return render(request, 'stats.html', {'killedByNames': cause_of_death, 
										  'killedBy': death, 
										  'quotaOnBoardLocal': quota_per, 
										  'quotaOnBoardGlobal': quota_glo, 
										  'playerCount': player_count})
	
@csrf_exempt
def saveMatchRecord(request):
	if request.method == "POST":	 
		try:
			data = json.loads(request.body)
			record = MatchRecord.objects.create(
				steamID = data["steamID"],
				stepsTaken = data["stepsTaken"],
				timeAlive = data["timeAlive"],
				timesScanned = data["timesScanned"],
				scrapUpTotal = data["scrapUpTotal"],
				scrapToShip = data["scrapToShip"],
				#level name needs to be parsed to remove level7
				levelName = remove_level_number(data["levelName"]),
				daysPlayed = data["daysPlayed"],
				quotasFinished = data["quotasFinished"],
				causeOfDeath = clean_cause_of_death(data["causeOfDeath"]),
				roundID = data["roundID"],
				moonSeed = data["moonSeed"],
				weather = data["weather"]
			)
			
			return JsonResponse({"message": "Game Record saved successfully!"}, status=201)
		except Exception as e:
			return JsonResponse({"Error: ", str(e)}, status=400)
	return JsonResponse({"error": "Invalid request"}, status=405)

def search_redirect(request):
	steamID = request.GET.get('search')
	if steamID:
		return redirect(f"/players/{steamID}/")
	return redirect("")

def player_stats(request, steamid):
	player_stats = MatchRecord.objects.filter(steamID=steamid)
	if not player_stats.exists():
		context = {
			"error": "Match stats not found for the given Steam ID.",
			"description": "Make sure you have typed in the Steam ID correctly.\nIf you logged in through Steam, make sure you have used your Steam account to play one or more rounds of Lethal Company with the Lethal Tracker mod installed."
		}
		return render(request, '404.html', context)
	
	player_page = player_stats[::-1]
	paginator = Paginator(player_page, 5)
	page_number = request.GET.get('page')
	page_obj = paginator.get_page(page_number)
	
	# Creates table for total stats
	best_stats = player_stats.aggregate (
		roundCount=Count("roundID"),
		avgSteps=Avg("stepsTaken"),
		avgScan=Avg("timesScanned"),
		avgScrapUp=Avg("scrapUpTotal"),
		avgScrapShip=Avg("scrapToShip"),
		avgTimeAlive=Avg("timeAlive"),
		highestScrapUp=Max("scrapUpTotal"),
		highestScrapShip=Max("scrapToShip"),
		highestTimeAlive=Max("timeAlive"),
	)

	deathCount = player_stats.filter(~Q(causeOfDeath="None")).count()
	if deathCount:
		best_stats["deathCount"] = deathCount
		best_stats["deathPercent"] = (deathCount / best_stats["roundCount"]) * 100
 
	favoriteLevel = player_stats.values("levelName").annotate(count=Count("levelName")).order_by("-count").first()
	if favoriteLevel:
		best_stats["favoriteLevel"] =favoriteLevel["levelName"]
		best_stats["favoriteLevelCount"] = favoriteLevel["count"]

		fbest_stats = player_stats.filter(levelName=favoriteLevel["levelName"]).aggregate(
			bestStepsTaken=Max("stepsTaken"),
			bestTimeAlive=Max("timeAlive"),
			bestTimesScanned=Max("timesScanned"),
			bestScrapUpTotal=Max("scrapUpTotal"),
			bestScrapToShip=Max("scrapToShip"),
		)
		
		for key, value in fbest_stats.items():
			best_stats[key] = value
 
	# Creates table for most played with
	playedWithRounds = MatchRecord.objects.filter(steamID=steamid).values_list("roundID", flat=True)
 
	top_players = (
		MatchRecord.objects.filter(roundID__in=playedWithRounds)
		.exclude(steamID=steamid)
		.values("steamID")
		.annotate(count=Count("steamID"))
		.order_by("-count")[:5]
	)

	enriched_players = []
	for player in top_players:
		steam_id = player["steamID"]
		profile = get_steam_profile(steam_id)
		enriched_players.append({
			"steamID" : steam_id,
			"count": player["count"],
			"nickname": profile.nickname if profile else "Unknown",
			"profilePicMedium": profile.profilePicMedium if profile else "",
		})
 
	try:
		steam_profile = get_steam_profile(steamid)
	except Exception as e:
		steam_profile = None
 
	return render(request, "player_stats.html", {'page_obj': page_obj, 'player_info': steam_profile, 'best_stats': best_stats, 'played_with': enriched_players})

def match_stats(request, roundid):
	match_stats = MatchRecord.objects.filter(roundID=roundid)

	if not match_stats.exists():
		context = {
			"error": "Stats not found for the given match ID.",
			"description": "Make sure you have navigated to this page from a player page."
		}
		return render(request, "404.html", context)
	
	enriched_stats = []
	for record in match_stats:
		profile = get_steam_profile(record.steamID)
		enriched_stats.append({
			"record": record,
			"profile": profile if profile else None,
			"nickname": profile.nickname if profile else record.steamID,
			"profilePic": profile.profilePicMedium if profile else None,
		})
	
	return render(request, "match_stats.html", {"match_stats": enriched_stats})

def privacy(request):
	return render(request, "privacy.html")

def login(request):
	return render(request, "login.html")

def logout(request):
	auth_logout(request)
	return redirect("/")

def fourtwonine(request):
	return render(request, "429.html", status=429)

def toggle_crt(request):
	crt_disabled = request.session.get("crt_disabled", False)
	request.session["crt_disabled"] = not crt_disabled
	return redirect(request.META.get("HTTP_REFERER", "/"))

def my_matches(request):
	if (request.user.is_authenticated):
		try:
			social_user = request.user.social_auth.get(provider='steam')
			steam_id = social_user.uid
			print(f"Steam ID: {steam_id}")
		except UserSocialAuth.DoesNotExist:
			steam_id = None
			print("Steam ID is NONE")
	
		if steam_id:
			return redirect(f"/players/{steam_id}/")
		return redirect("/")
	else:
		return render(request, "login.html")

