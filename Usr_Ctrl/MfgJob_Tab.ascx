<%@ Control Language="VB" AutoEventWireup="false" CodeFile="MfgJob_Tab.ascx.vb" Inherits="Usr_Ctrl_MfgJob_Tab" %>
<%-- Job tabs (Job Card / Production Details / Job Completion) — pill tabs in the
     redesign style (was a strip of topmnu_*.jpg images). Each page's fnClick(n)
     still does the navigation; the tab for the current page is highlighted. --%>
<div class="qsx-jobtabs" role="tablist">
    <button type="button" class="qsx-jobtab" data-page="tn_jobcard.aspx" onclick="fnClick(1); return false;"><i class="ti ti-clipboard-list"></i> Job Detail</button>
    <button type="button" class="qsx-jobtab" data-page="tn_productiondetails.aspx" onclick="fnClick(2); return false;"><i class="ti ti-package"></i> Raw Material Details</button>
    <button type="button" class="qsx-jobtab" data-page="tn_mfgjob_completion.aspx" onclick="fnClick(3); return false;"><i class="ti ti-circle-check"></i> Job Completion</button>
</div>
<script type="text/javascript">
    (function () {
        var page = (location.pathname.split('/').pop() || '').toLowerCase();
        var tabs = document.querySelectorAll('.qsx-jobtab');
        for (var i = 0; i < tabs.length; i++) {
            if (tabs[i].getAttribute('data-page') === page) {
                tabs[i].className += ' is-active';
                tabs[i].setAttribute('aria-selected', 'true');
            }
        }
    })();
</script>
